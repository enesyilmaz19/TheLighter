using TheLighter.Akis;
using UnityEngine.UIElements;
using static TheLighter.Istemci.Arayuz;

namespace TheLighter.Istemci
{
    /// <summary>Ana menü: elden ele, online, nasıl oynanır, ayarlar (ses, müzik, dil), oyundan çık.</summary>
    public sealed class AnaMenuEkrani : IEkran, IYenidenKurulur, IGeriTusu
    {
        readonly Uygulama uygulama;
        readonly VisualElement nasil;
        readonly AyarlarPaneli ayarlar;
        readonly OnayPerdesi onay = new OnayPerdesi();

        public VisualElement Kok { get; }

        public AnaMenuEkrani(Uygulama uygulama)
        {
            this.uygulama = uygulama;
            Kok = Kutu("ekran", "ana-menu");

            Kok.Add(Esnek());
            // Logo görsel (Kaynak~/uret.py); adı metinden de okunsun diye logonun altında alt başlık şeridi.
            Kok.Add(Logo());
            Kok.Add(Yazi(Metin.Al("menu.alt_baslik"), "logo-alt"));
            Kok.Add(Esnek());

            Kok.Add(Nefes(IkonluButon("telefon", Metin.Al("menu.elden_ele"), uygulama.Kurulum, "buton-birincil", "buton-buyuk")));
            Kok.Add(IkonluButon("dunya", Metin.Al("menu.online"), () => uygulama.OnlineMenu(null), "buton-mor"));

            // İkincil işler yan yana, küçük: menü kalabalık görünmesin.
            ayarlar = new AyarlarPaneli(uygulama);
            var alt = Kutu("satir", "menu-alt-satir");
            alt.Add(IkonluButon("soru", Metin.Al("menu.nasil_oynanir"), NasilAcKapa, "buton-ikincil", "menu-alt-dugme"));
            alt.Add(IkonluButon("ayar", Metin.Al("menu.ayarlar"), ayarlar.Ac, "buton-ikincil", "menu-alt-dugme"));
            Kok.Add(alt);
            Kok.Add(IkonluButon("cikis", Metin.Al("menu.cikis"), uygulama.OyundanCik, "buton-ikincil", "buton-sade"));

            nasil = Kutu("menu-perde", "gizli");
            var kutu = Kutu("menu-kutu");
            var kaydirma = new ScrollView(ScrollViewMode.Vertical);
            kaydirma.AddToClassList("kaydirma");
            kaydirma.Add(Yazi(Metin.Al("nasil.baslik"), "baslik"));
            kaydirma.Add(Yazi(Metin.Al("nasil.metin"), "aciklama"));
            kutu.Add(kaydirma);
            kutu.Add(Buton(Metin.Al("genel.tamam"), NasilAcKapa, "buton-birincil"));
            nasil.Add(kutu);
            Kok.Add(nasil);
            Kok.Add(ayarlar.Kok);
            Kok.Add(onay.Kok);
        }

        public GeriEkrani GeriTuru => GeriEkrani.AnaMenu;

        /// <summary>Geri tuşu ana menüde: uygulamadan çıkılsın mı? (habersiz kapanmaz).</summary>
        public void CikisSor() => onay.Sor("oyun.cikis_soru", "oyun.cikis_ipucu", "oyun.cikis_evet", uygulama.OyundanCik);

        public IEkran YenidenKur()
        {
            var e = new AnaMenuEkrani(uygulama);
            e.ayarlar.Ac();
            return e;
        }

        void NasilAcKapa()
        {
            nasil.EnableInClassList("gizli", !nasil.ClassListContains("gizli"));
        }

        public void Guncelle(float gecenSn) { }

        public void ArkaPlanaGecti() { }
    }
}
