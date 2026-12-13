using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TheLighter.Istemci
{
    /// <summary>UI Toolkit öğelerini kısa yoldan kurmak için. Görünüş Stil.uss'te, burada sadece sınıf adları.</summary>
    public static class Arayuz
    {
        /// <summary>Resources altındaki görseller (Assets/UI/Kaynak~/uret.py üretir).</summary>
        const string GorselYolu = "TheLighter/Gorsel/";

        /// <summary>Avatar yüzü sayısı (avatar-yuz-0..5). Oyuncunun rengi kaçıncıysa yüzü de ona göre.</summary>
        public const int YuzSayisi = 6;

        static readonly Dictionary<string, Texture2D> dokular = new Dictionary<string, Texture2D>();
        static readonly Color32[] OyuncuRenkleri =
        {
            new Color32(0xFF, 0x6B, 0x6B, 0xFF),
            new Color32(0x4E, 0xCD, 0xC4, 0xFF),
            new Color32(0xFF, 0xD1, 0x66, 0xFF),
            new Color32(0x6A, 0x8D, 0xFF, 0xFF),
            new Color32(0xC7, 0x7D, 0xFF, 0xFF),
            new Color32(0x06, 0xD6, 0xA0, 0xFF),
            new Color32(0xFF, 0x9F, 0x1C, 0xFF),
            new Color32(0xF1, 0x5B, 0xB5, 0xFF),
            new Color32(0x8A, 0xC9, 0x26, 0xFF),
            new Color32(0x00, 0xBB, 0xF9, 0xFF),
        };

        public static VisualElement Kutu(params string[] siniflar)
        {
            var v = new VisualElement();
            foreach (var s in siniflar) v.AddToClassList(s);
            Canlandir(v);
            return v;
        }

        // ---------- Animasyon (USS geçişleriyle; kütüphane yok) ----------

        /// <summary>
        /// Sınıfına göre kendiliğinden oynayan animasyonlar: katman (menu-perde) her açılışta solup büyüyerek gelir,
        /// ifşa kartı patlayarak, güme kartı dumanla. Görünüş Stil.uss'te (".acilis", ".giris").
        /// </summary>
        static void Canlandir(VisualElement v)
        {
            if (v.ClassListContains("menu-perde"))
            {
                // Gizliyken (display: none) boyutu sıfır; göründüğü an animasyon başlar.
                v.RegisterCallback<GeometryChangedEvent>(e =>
                {
                    if (e.oldRect.width <= 0f && e.newRect.width > 0f) Belir(v, "acilis");
                });
            }
            if (v.ClassListContains("ifsa-karti") || v.ClassListContains("gume-karti")) Belir(v);
        }

        /// <summary>
        /// Giriş animasyonu: sınıf hemen eklenir, birkaç kare sonra kalkar; USS'teki geçiş başlangıçtan son hâline oynar.
        /// Öğe henüz ekranda değilse eklenince başlar.
        /// </summary>
        public static void Belir(VisualElement e, string sinif = "giris", long gecikmeMs = 40)
        {
            e.AddToClassList(sinif);
            e.schedule.Execute(() => e.RemoveFromClassList(sinif)).StartingIn(gecikmeMs);
        }

        /// <summary>
        /// Çakmak B'den C'ye dönerek uçar (mini oyun perdesi): solda B'nin rengi, sağda C'nin, aradan alev geçer.
        /// Masa ve 3D çakmak ayrı karar (docs/Gorsel.md); bu, ekranlardaki yer tutucu.
        /// </summary>
        public static VisualElement CakmakUcusu(int renkB, int renkC)
        {
            var kap = Kutu("ucus");
            kap.pickingMode = PickingMode.Ignore;
            kap.Add(RenkNoktasi(renkB, "ucus-nokta"));
            kap.Add(Esnek());
            kap.Add(RenkNoktasi(renkC, "ucus-nokta"));
            var alev = Kutu("ucan-alev");
            alev.pickingMode = PickingMode.Ignore;
            kap.Add(alev);
            Belir(alev, "giris", 300);
            return kap;
        }

        /// <summary>Sınıfı belli aralıkla açıp kapatır (nabız, titreşim). Öğe ekrandan çıkınca kendiliğinden durur.</summary>
        public static void Nabiz(VisualElement e, string sinif, long ms)
        {
            e.schedule.Execute(() => e.ToggleInClassList(sinif)).Every(ms);
        }

        public static Label Yazi(string metin, params string[] siniflar)
        {
            var l = new Label(metin);
            // Oyuncunun yazdığı isim ve soru da etiketlere düşer: "<size=500>" herkesin ekranını bozmasın (Guvenlik.md).
            l.enableRichText = false;
            foreach (var s in siniflar) l.AddToClassList(s);
            return l;
        }

        public static Button Buton(string metin, Action tik, params string[] siniflar)
        {
            var b = new Button(tik) { text = metin, enableRichText = false };
            b.AddToClassList("buton");
            foreach (var s in siniflar) b.AddToClassList(s);
            return b;
        }

        /// <summary>
        /// Dikey kaydırma alanı. Yatay çubuk hiç çıkmaz: içerik birkaç piksel taşınca bile çubuk görünüyordu
        /// (ScrollView çubuğun görünürlüğünü kendisi yazdığı için USS'le gizlenemiyor).
        /// </summary>
        public static ScrollView Kaydirma()
        {
            var k = new ScrollView(ScrollViewMode.Vertical);
            k.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            return k;
        }

        /// <summary>Kalan boşluğu dolduran öğe.</summary>
        public static VisualElement Esnek() => Kutu("esnek");

        public static Color OyuncuRengi(int renk)
        {
            int n = OyuncuRenkleri.Length;
            return OyuncuRenkleri[((renk % n) + n) % n];
        }

        // ---------- Görseller ----------

        /// <summary>Resources/TheLighter/Gorsel altındaki bir doku (bir kez yüklenir). Yoksa null: öğe boş kalır, oyun bozulmaz.</summary>
        public static Texture2D Doku(string ad)
        {
            if (!dokular.TryGetValue(ad, out var doku) || doku == null)
            {
                doku = Resources.Load<Texture2D>(GorselYolu + ad);
                dokular[ad] = doku;
            }
            return doku;
        }

        /// <summary>Bir görsel: boyutu ve yeri sınıfından (Stil.uss), oranı korunur. Dokunmaya kapalı.</summary>
        public static VisualElement Resim(string ad, params string[] siniflar)
        {
            var v = Kutu(siniflar);
            v.AddToClassList("resim");
            v.pickingMode = PickingMode.Ignore;
            var doku = Doku(ad);
            if (doku != null) v.style.backgroundImage = new StyleBackground(doku);
            return v;
        }

        /// <summary>Beyaz ikon (Material Symbols); rengi Stil.uss'te boyanır.</summary>
        public static VisualElement Ikon(string ad, params string[] siniflar)
        {
            var v = Resim("ikon-" + ad, siniflar);
            v.AddToClassList("ikon");
            return v;
        }

        /// <summary>
        /// İkonlu düğme: ikon ve yazı yan yana, ortada. Yazı düğmenin kendi metni değil ayrı bir etiket:
        /// çocuğu olan düğme kendi metnini ölçmez, yan yana dizilince (üst çubuk) sıfır genişliğe ezilirdi.
        /// </summary>
        public static Button IkonluButon(string ikon, string metin, Action tik, params string[] siniflar)
        {
            var b = Buton("", tik, siniflar);
            b.AddToClassList("ikonlu");
            b.Add(Ikon(ikon, "buton-ikon"));
            var yazi = Yazi(metin, "buton-yazi");
            yazi.pickingMode = PickingMode.Ignore;
            b.Add(yazi);
            return b;
        }

        /// <summary>
        /// Oyuncunun avatarı: kendi renginde yuvarlak bir surat. Her renk sırasına bir yüz düşer (gülen, göz kırpan,
        /// gözlüklü...). 10 renk, 6 yüz: 10'dan kalabalıkta aynı renge düşen iki kişi yüzünden ayırt edilir.
        /// </summary>
        public static VisualElement Avatar(int renk, string sinif = "renk-noktasi")
        {
            var v = Resim("avatar-govde", sinif, "avatar");
            v.style.unityBackgroundImageTintColor = OyuncuRengi(renk);
            int yuz = ((renk % YuzSayisi) + YuzSayisi) % YuzSayisi;
            v.Add(Resim("avatar-yuz-" + yuz, "avatar-yuz"));
            return v;
        }

        /// <summary>Uygulamanın logosu: dönen ışık huzmeleri, önde zıplayarak gelen yazı (i'nin noktası alev).</summary>
        public static VisualElement Logo(string sinif = "logo-kap")
        {
            var kap = Kutu(sinif);
            kap.pickingMode = PickingMode.Ignore;
            var isin = Resim("isinlar", "logo-isinlar");
            var yazi = Resim("logo", "logo-resim");
            kap.Add(isin);
            kap.Add(yazi);

            // Huzmeler yavaşça döner; logo bir kez fırlar, sonra hafifçe süzülür.
            float basla = Time.realtimeSinceStartup;
            isin.schedule.Execute(() =>
            {
                float t = Time.realtimeSinceStartup - basla;
                isin.style.rotate = new Rotate(new Angle(t * 9f % 360f, AngleUnit.Degree));
            }).Every(33);
            Firlat(yazi, 0.1f, 0.7f, 0.3f, () =>
            {
                float b = Time.realtimeSinceStartup;
                yazi.schedule.Execute(() =>
                {
                    float t = Time.realtimeSinceStartup - b;
                    yazi.style.translate = new Translate(0f, Mathf.Sin(t * 1.8f) * 10f);
                    yazi.style.rotate = new Rotate(new Angle(Mathf.Sin(t * 0.9f) * 1.2f, AngleUnit.Degree));
                }).Every(33);
            });
            return kap;
        }

        public static VisualElement RenkNoktasi(int renk, string sinif = "renk-noktasi")
        {
            var v = Avatar(renk, sinif);
            if (sinif != "perde-renk") return v;

            // Perdedeki büyük renk: "telefon sende" diye atar, arkasında kendi renginde bir hale.
            var kap = Kutu("perde-renk-kap");
            kap.pickingMode = PickingMode.Ignore;
            var hale = Kutu("perde-hale");
            hale.pickingMode = PickingMode.Ignore;
            hale.style.unityBackgroundImageTintColor = OyuncuRengi(renk);
            kap.Add(hale);
            kap.Add(v);
            Nabiz(v, "nabiz", 900);
            Nabiz(hale, "nabiz", 900);
            return kap;
        }

        /// <summary>Oyuncu seçme çipi: renk noktası + isim.</summary>
        public static Button OyuncuCipi(string isim, int renk, Action tik)
        {
            var b = Buton("", tik, "cip");
            b.Add(RenkNoktasi(renk));
            var y = Yazi(isim, "cip-yazi");
            y.pickingMode = PickingMode.Ignore;
            b.Add(y);
            return b;
        }

        /// <summary>
        /// Katman (menu-perde) geri tuşuyla kapatılınca sadece gizlenmesin, bu çalışsın (ör. oyun menüsü süreyi yeniden başlatır).
        /// </summary>
        public static void Kapaninca(VisualElement katman, Action kapat) => katman.userData = kapat;

        /// <summary>Geri tuşu bu katmanı kapatmaz (AFK, "oyuncu bekleniyor": durumdan açılıp kapanırlar).</summary>
        public static void Kapanmaz(VisualElement katman) => katman.AddToClassList("kapanmaz");

        /// <summary>
        /// Uzun basınca (yarım saniye, parmak kaymadan): sohbet satırında ve oyuncu listesinde "Engelle / Raporla" için.
        /// Kısa dokunuş öğenin kendi işini yapar.
        /// </summary>
        public static void UzunBas(VisualElement e, Action eylem, long ms = 500)
        {
            IVisualElementScheduledItem bekleyen = null;
            Vector2 baslangic = default;
            e.RegisterCallback<PointerDownEvent>(ev =>
            {
                // Satırdaki bir düğmeye basılıyorsa (at, …) o düğmenin işi: uzun basma sayılmaz.
                if (ev.target is VisualElement hedef && hedef != e && hedef.GetFirstOfType<Button>() != null) return;
                baslangic = ev.position;
                bekleyen?.Pause();
                bekleyen = e.schedule.Execute(() => { bekleyen = null; eylem(); }).StartingIn(ms);
            });
            e.RegisterCallback<PointerMoveEvent>(ev =>
            {
                if (bekleyen != null && ((Vector2)ev.position - baslangic).sqrMagnitude > 40f * 40f)
                {
                    bekleyen.Pause();
                    bekleyen = null;
                }
            });
            EventCallback<PointerUpEvent> birak = _ => { bekleyen?.Pause(); bekleyen = null; };
            e.RegisterCallback(birak);
            e.RegisterCallback<PointerLeaveEvent>(_ => { bekleyen?.Pause(); bekleyen = null; });
            e.RegisterCallback<PointerCancelEvent>(_ => { bekleyen?.Pause(); bekleyen = null; });
        }

        /// <summary>
        /// Butonu kısa bir süre kapalı tutar. Önceki ekranda art arda basılan bir parmak
        /// perdeyi yanlışlıkla kaldırmasın diye.
        /// </summary>
        public static void GecikmeliAc(VisualElement e, long ms = 800)
        {
            e.SetEnabled(false);
            e.schedule.Execute(() => e.SetEnabled(true)).StartingIn(ms);
        }

        /// <summary>Kalan süre, yukarı yuvarlanmış saniye.</summary>
        public static string Sure(int kalanMs)
        {
            return Mathf.CeilToInt(Mathf.Max(0, kalanMs) / 1000f).ToString();
        }

        public static void SureyiYaz(Label etiket, int kalanMs, int azEsikMs = 5000)
        {
            etiket.text = Sure(kalanMs);
            bool az = kalanMs <= azEsikMs;
            etiket.EnableInClassList("sure-az", az);
            // Süre azken saniyede iki kez büyüyüp küçülür.
            etiket.EnableInClassList("sure-nabiz", az && kalanMs > 0 && (Environment.TickCount / 250) % 2 == 0);
        }

        // ---------- Ara geçişler (kodla; USS geçişinin yetmediği yerde) ----------
        // Öğenin kendi stiline (inline) yazar, bitince stili geri bırakır: USS'teki hâl (seçili, basılı...) yine geçerli olur.

        /// <summary>Hafifçe hedefi aşıp geri oturur (zıplama hissi).</summary>
        public static float CikisGeri(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }

        public static float CikisKubik(float t)
        {
            float u = 1f - t;
            return 1f - u * u * u;
        }

        /// <summary>Lastik gibi sallanarak oturur.</summary>
        public static float CikisElastik(float t)
        {
            if (t <= 0f) return 0f;
            if (t >= 1f) return 1f;
            const float c4 = 2f * Mathf.PI / 3f;
            return Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * 10f - 0.75f) * c4) + 1f;
        }

        /// <summary>
        /// <paramref name="sureSn"/> boyunca her karede <paramref name="uygula"/>(eğri(t)) çağrılır (t: 0→1).
        /// Gecikme sırasında başlangıç hâli görünür. Öğe ekrandan kalkınca kendiliğinden durur.
        /// </summary>
        public static void Tween(VisualElement e, float sureSn, Func<float, float> egri, Action<float> uygula,
            float gecikmeSn = 0f, Action bitti = null)
        {
            float basla = Time.realtimeSinceStartup + gecikmeSn;
            float sure = Mathf.Max(0.01f, sureSn);
            bool bitmis = false;
            uygula(egri(0f));
            e.schedule.Execute(() =>
            {
                if (bitmis) return;
                float t = (Time.realtimeSinceStartup - basla) / sure;
                if (t < 0f) return;
                if (t >= 1f)
                {
                    t = 1f;
                    bitmis = true;
                }
                uygula(egri(t));
                if (bitmis && bitti != null) bitti();
            }).Every(16).Until(() => bitmis);
        }

        /// <summary>Küçükten büyüyüp hedefi aşarak gelir (logo, kart, avatar).</summary>
        public static void Firlat(VisualElement e, float gecikmeSn = 0f, float sureSn = 0.45f, float baslangic = 0.4f,
            Action bitti = null)
        {
            // Sıralı girişe ayrıca katılmasın (iki animasyon aynı saydamlığa yazmasın).
            e.AddToClassList("kendi-animasyonu");
            Tween(e, sureSn, CikisGeri, t =>
            {
                float s = Mathf.LerpUnclamped(baslangic, 1f, t);
                e.style.scale = new Scale(new Vector3(s, s, 1f));
                e.style.opacity = Mathf.Clamp01(t * 2f);
            }, gecikmeSn, () =>
            {
                e.style.scale = StyleKeyword.Null;
                e.style.opacity = StyleKeyword.Null;
                if (bitti != null) bitti();
            });
        }

        /// <summary>Bir an şişip geri döner (puan, kazanan, seçim).</summary>
        public static void Zipla(VisualElement e, float guc = 0.18f, float sureSn = 0.35f, float gecikmeSn = 0f)
        {
            Tween(e, sureSn, t => t, t =>
            {
                float s = 1f + guc * Mathf.Sin(t * Mathf.PI);
                e.style.scale = new Scale(new Vector3(s, s, 1f));
            }, gecikmeSn, () => e.style.scale = StyleKeyword.Null);
        }

        /// <summary>Sarsıntı: ifşa anı, tetik, güme. Giderek söner.</summary>
        public static void Sars(VisualElement e, float guc = 16f, float sureSn = 0.45f, float gecikmeSn = 0f)
        {
            var r = new System.Random();
            e.AddToClassList("kendi-animasyonu");
            Tween(e, sureSn, t => t, t =>
            {
                float k = (1f - t) * guc;
                e.style.translate = new Translate((float)(r.NextDouble() * 2 - 1) * k, (float)(r.NextDouble() * 2 - 1) * k * 0.6f);
            }, gecikmeSn, () => e.style.translate = StyleKeyword.Null);
        }

        /// <summary>Kendi animasyonu olan ya da görünmeyen öğeler sıralı girişe katılmaz.</summary>
        static bool SiradaDegil(VisualElement e)
        {
            return e.ClassListContains("gizli") || e.ClassListContains("esnek") || e.ClassListContains("menu-perde")
                || e.ClassListContains("ifsa-karti") || e.ClassListContains("gume-karti") || e.ClassListContains("bildirim")
                || e.ClassListContains("kivilcimlar") || e.ClassListContains("ters") || e.ClassListContains("kendi-animasyonu");
        }

        /// <summary>
        /// Kabın çocukları sırayla, biraz aşağıdan süzülerek gelir (ekranlar, listeler, oyun sonu kartları).
        /// ScrollView verilirse içindekiler.
        /// </summary>
        public static void SiraylaBelir(VisualElement kap, float aralikSn = 0.055f, float ilkGecikmeSn = 0.04f, int enFazla = 12)
        {
            int i = 0;
            foreach (var cocuk in kap.Children())
            {
                if (SiradaDegil(cocuk)) continue;
                var oge = cocuk;
                float gecikme = ilkGecikmeSn + Mathf.Min(i, enFazla) * aralikSn;
                i++;
                Tween(oge, 0.42f, CikisKubik, t =>
                {
                    oge.style.opacity = Mathf.Clamp01(t * 1.5f);
                    oge.style.translate = new Translate(0f, (1f - t) * 56f);
                }, gecikme, () =>
                {
                    oge.style.opacity = StyleKeyword.Null;
                    oge.style.translate = StyleKeyword.Null;
                });
            }
        }

        /// <summary>Ana düğme nefes alır gibi büyüyüp küçülür (USS ".nefes"); basınca yine içeri göçer.</summary>
        public static T Nefes<T>(T e) where T : VisualElement
        {
            e.AddToClassList("nefes-al");
            Nabiz(e, "nefes", 900);
            return e;
        }
    }
}
