using Cakmak.Kurallar;
using TheLighter.Akis;
using UnityEngine.UIElements;
using static TheLighter.Istemci.Arayuz;

namespace TheLighter.Istemci
{
    /// <summary>
    /// Herkesin baktığı sonuç ekranı: ifşa ya da güme. Süre bitince kural motoru kendiliğinden yeni tura geçer.
    /// Bu turda ceza çekildiyse önce çark döner, kartlar açılır; "Tamam" denene kadar saat durur (akış).
    /// Takım Düellosu'nda turun puanları ve skor tabelası.
    /// </summary>
    sealed class SonucParcasi : IOyunParcasi
    {
        readonly Label sure;

        public VisualElement Kok { get; }

        public SonucParcasi(IOyunAkisi akis, EkranDurumu e)
        {
            var g = e.Gorunum;
            Kok = Kutu("parca", "sonuc");

            // Bir turda 3-4 ceza çekilebilir: orta kısım kayar, "Tamam" butonu ve alt satır hep ekranda kalır.
            var orta = new ScrollView(ScrollViewMode.Vertical);
            orta.AddToClassList("kaydirma");
            Kok.Add(orta);

            if (g.SonMiniOyun != null) orta.Add(ElKarti(akis, g, g.SonMiniOyun));
            if (g.SonOylama != null)
                orta.Add(Yazi(Metin.Al("sonuc.oylama", g.SonOylama.Ifsa, g.SonOylama.Gume), "banner"));

            // Çakmak Gecesi: düello oynanmadı (Hakem'in kararı ya da Söndürücü). Kimin yaptığı yok.
            if (e.DuelloNotu != DuelloNotu.Yok)
                orta.Add(Yazi(Metin.Al(e.DuelloNotu == DuelloNotu.HakemKarari ? "gece.hakem_karari" : "gece.sonduruldu"), "banner"));
            orta.Add(e.Tur == EkranTuru.Ifsa ? IfsaKarti(akis, g) : GumeKarti(akis, g));
            // Kulak ve Dinleyici: güme giden soruyu sadece bu ekranda, sadece kendi görünümlerinde (online). Ana Plan 8.5'in tek istisnası.
            if (e.Tur == EkranTuru.Gume && !string.IsNullOrEmpty(g.KulakSorusu))
            {
                var kulak = Kutu("okuma-alani", "gece-kulak");
                kulak.Add(Yazi(Metin.Al("gece.duydun"), "ipucu"));
                kulak.Add(Yazi(g.KulakSorusu, "okuma-soru"));
                orta.Add(kulak);
            }

            // Takım Düellosu: bu turun puanları ("+1 Mavi", "İfşa bonusu") ve skor. Online'da puan anı bildirimle gelir.
            foreach (var p in e.PuanAnlari) orta.Add(Takim.PuanDuyurusu(akis, p));
            if (g.Oyun == OyunTuru.Takim) orta.Add(Takim.Tabela(g));

            // Bu turun cezaları (yanma kartları mini oyun perdesinde gösterildi ama burada da hatırlatılır).
            if (g.TurCezalari.Count > 0)
            {
                if (e.CezaOnayBekliyor)
                {
                    var tamam = Buton(Metin.Al("ceza.tamam"), akis.CezalariOnayla, "buton-birincil");
                    tamam.AddToClassList("gizli");
                    orta.Add(Tekrar.Cark(akis, g.TurCezalari, () =>
                    {
                        tamam.RemoveFromClassList("gizli");
                        GecikmeliAc(tamam);
                    }));
                    Kok.Add(tamam);
                }
                else
                {
                    var alan = Kutu("ceza-alani");
                    foreach (var c in g.TurCezalari) alan.Add(Tekrar.CezaKarti(akis, c));
                    orta.Add(alan);
                }
            }

            // Sıra her durumda C'ye geçer (Yön Değişti'de rastgele birine). Son turda "sıra geçiyor" yazılmaz.
            string sonraki = akis.Isim(g.C);
            bool sonTur = g.ToplamTur > 0 && g.Tur >= g.ToplamTur;
            string sira = sonTur ? Metin.Al("sonuc.son_tur")
                : g.Kaos == KaosKurali.YonDegisti ? Tekrar.KaosAdi(g.Kaos)
                : Metin.Al("sonuc.sira", sonraki, TurkceEk.Yonelme(sonraki));

            var alt = Kutu("satir");
            alt.Add(Yazi(sira, "aciklama"));
            alt.Add(Esnek());
            sure = Yazi("", "sure");
            alt.Add(sure);
            Kok.Add(alt);
        }

        static VisualElement ElKarti(IOyunAkisi akis, Gorunum g, MiniOyunSonucu s)
        {
            var kart = Kutu("el-karti");
            // İki taraf karşı karşıya: avatar, attığı el (taş, kağıt, makas, zar, sayı), kazananın üstünde kupa.
            // Kazananı kural motoru söyler (CKazandi); burada sadece gösterilir.
            var vs = Kutu("el-vs");
            vs.Add(ElTarafi(akis, g.B, s.BHamle, s.Tur, s.BZar, s.ZarlaKarar, !s.CKazandi));
            vs.Add(Yazi(Metin.Al("el.vs"), "el-vs-yazi"));
            vs.Add(ElTarafi(akis, g.C, s.CHamle, s.Tur, s.CZar, s.ZarlaKarar, s.CKazandi));
            kart.Add(vs);
            kart.Add(Yazi(ElYazisi.AcilanEl(akis, g, s), "el-hamleler"));
            if (s.ZarlaKarar) kart.Add(Yazi(Metin.Al("el.zarla_karar", akis.Isim(g.B), s.BZar, akis.Isim(g.C), s.CZar), "ipucu"));
            if (s.SureDoldu) kart.Add(Yazi(Metin.Al("el.sure_doldu"), "ipucu"));
            kart.Add(Yazi(Metin.Al("el.kazandi", akis.Isim(s.CKazandi ? g.C : g.B)), "el-kazanan"));
            return kart;
        }

        static VisualElement ElTarafi(IOyunAkisi akis, OyuncuId? kim, Hamle? hamle, MiniOyunTuru tur, int zar, bool zarlaKarar,
            bool kazandi)
        {
            var taraf = Kutu("el-taraf", kazandi ? "el-kazanan-taraf" : "el-kaybeden-taraf");
            var ust = Kutu("el-ust");
            if (kazandi)
            {
                var kupa = Ikon("kupa", "el-kupa");
                ust.Add(kupa);
                Firlat(kupa, 0.55f, 0.5f, 0.2f);
            }
            taraf.Add(ust);
            if (kim.HasValue) taraf.Add(RenkNoktasi(akis.Sira(kim.Value), "el-avatar"));
            var resim = HamleResmi(hamle, tur, zar, zarlaKarar);
            if (resim != null)
            {
                taraf.Add(resim);
                Firlat(resim, 0.25f, 0.5f, 0.2f);
            }
            return taraf;
        }

        /// <summary>Açılan elin resmi: zar (zarla karar verildiyse de), taş/kağıt/makas ya da tek-çiftte tutulan sayı.</summary>
        static VisualElement HamleResmi(Hamle? hamle, MiniOyunTuru tur, int zar, bool zarlaKarar)
        {
            if (tur == MiniOyunTuru.Zar || zarlaKarar)
                return zar >= 1 && zar <= 6 ? Resim("zar-" + zar, "el-hamle") : null;
            if (!hamle.HasValue) return null;
            var h = hamle.Value;
            if (h.Tur == MiniOyunTuru.Tkm)
                return Resim(h.Tkm == TkmSecim.Tas ? "tas" : h.Tkm == TkmSecim.Kagit ? "kagit" : "makas", "el-hamle");
            if (h.Tur == MiniOyunTuru.TekCift)
            {
                var sayi = Kutu("el-hamle", "el-sayi");
                sayi.Add(Yazi(h.Sayi.ToString(), "el-sayi-yazi"));
                return sayi;
            }
            return null;
        }

        static VisualElement IfsaKarti(IOyunAkisi akis, Gorunum g)
        {
            string soran = akis.Isim(g.A);
            string cevap = akis.Isim(g.C);
            var kart = Kutu("ifsa-karti");
            // İfşa anı: kart patlar (Stil.uss), sonra sarsılır, konfeti yağar, alev ikonu fırlar.
            var ikon = Ikon("ates", "ifsa-ikon");
            kart.Add(ikon);
            Firlat(ikon, 0.35f, 0.6f, 0.1f);
            Sars(kart, 22f, 0.5f, 0.3f);
            Konfeti.Patlat(90, 0.5f, 0.38f);
            kart.Add(Yazi(Metin.Al("sonuc.ifsa_baslik"), "ifsa-baslik"));
            kart.Add(Yazi(g.IfsaFisilti || g.IfsaSoru == null
                ? Metin.Al("sonuc.ifsa_fisilti", soran)
                : Metin.Al("sonuc.ifsa_soru", g.IfsaSoru), "ifsa-soru"));
            kart.Add(Yazi(Metin.Al("sonuc.soran_cevap", soran, cevap), "ifsa-alt"));
            return kart;
        }

        static VisualElement GumeKarti(IOyunAkisi akis, Gorunum g)
        {
            var kart = Kutu("gume-karti");
            // Güme: soru kilitlenir, kimse görmez.
            var ikon = Ikon("kilit", "gume-ikon");
            kart.Add(ikon);
            Firlat(ikon, 0.45f, 0.6f, 1.8f);
            kart.Add(Yazi(Metin.Al("sonuc.gume_baslik"), "gume-baslik"));
            // Bedel: herkes "Ayşe bedel ödedi" diye görür (Ana Plan 8.1). Soru yine gizli.
            if (g.BedelOdendi) kart.Add(Yazi(Metin.Al("sonuc.bedel", akis.Isim(g.B)), "aciklama", "orta"));
            kart.Add(Yazi(Metin.Al("sonuc.gume_alt"), "aciklama", "orta"));
            return kart;
        }

        public void Guncelle(EkranDurumu e)
        {
            SureyiYaz(sure, e.Gorunum.KalanMs, 0);
        }
    }
}
