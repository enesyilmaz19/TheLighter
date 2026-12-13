using System;
using System.IO;
using NUnit.Framework;
using TheLighter.Akis;
using Cakmak.Kurallar;

namespace TheLighter.Tests
{
    [TestFixture]
    public class MetinTestleri
    {
        [Test]
        public void YonelmeEki()
        {
            Assert.AreEqual("Ali'ye", TurkceEk.Yonelme("Ali"));
            Assert.AreEqual("Ayşe'ye", TurkceEk.Yonelme("Ayşe"));
            Assert.AreEqual("Mehmet'e", TurkceEk.Yonelme("Mehmet"));
            Assert.AreEqual("Burak'a", TurkceEk.Yonelme("Burak"));
            Assert.AreEqual("Umut'a", TurkceEk.Yonelme("Umut"));
            Assert.AreEqual("Gül'e", TurkceEk.Yonelme("Gül"));
        }

        [Test]
        public void BulunmaEki()
        {
            Assert.AreEqual("Ali'de", TurkceEk.Bulunma("Ali"));
            Assert.AreEqual("Mehmet'te", TurkceEk.Bulunma("Mehmet"));
            Assert.AreEqual("Burak'ta", TurkceEk.Bulunma("Burak"));
            Assert.AreEqual("Can'da", TurkceEk.Bulunma("Can"));
            Assert.AreEqual("Elif'te", TurkceEk.Bulunma("Elif"));
        }

        [Test]
        public void IlgiVeBelirtmeEki()
        {
            Assert.AreEqual("Ali'nin", TurkceEk.Ilgi("Ali"));
            Assert.AreEqual("Burak'ın", TurkceEk.Ilgi("Burak"));
            Assert.AreEqual("Umut'un", TurkceEk.Ilgi("Umut"));
            Assert.AreEqual("Gül'ün", TurkceEk.Ilgi("Gül"));
            Assert.AreEqual("Duru'nun", TurkceEk.Ilgi("Duru"));
            Assert.AreEqual("Ali'yi", TurkceEk.Belirtme("Ali"));
            Assert.AreEqual("Mehmet'i", TurkceEk.Belirtme("Mehmet"));
            Assert.AreEqual("Burak'ı", TurkceEk.Belirtme("Burak"));
            Assert.AreEqual("Oğuz'u", TurkceEk.Belirtme("Oğuz"));
        }

        [Test]
        public void BuyukHarfliIsim()
        {
            Assert.AreEqual("IŞIK'a", TurkceEk.Yonelme("IŞIK"));
            Assert.AreEqual("İREM'e", TurkceEk.Yonelme("İREM"));
        }

        /// <summary>Yeni oyunlar: oyun adı ve tarifi, Köstebek'in kazananı ve nedeni (docs/Oyunlar.md).</summary>
        [Test]
        public void MetinTablosunda_OyunVeKostebekAnahtarlariVar()
        {
            string yol = Path.Combine("Assets", "UI", "Resources", "TheLighter", "Metinler.csv");
            var t = MetinTablosu.CsvOku(File.ReadAllText(yol));
            foreach (OyunTuru o in Enum.GetValues(typeof(OyunTuru)))
            {
                Assert.IsTrue(t.Var("oyun.ad." + o), "Eksik: oyun.ad." + o);
                Assert.IsTrue(t.Var("oyun.aciklama." + o), "Eksik: oyun.aciklama." + o);
            }
            foreach (KostebekKazanan k in Enum.GetValues(typeof(KostebekKazanan)))
                Assert.IsTrue(t.Var("kostebek.kazanan." + k), "Eksik: kostebek.kazanan." + k);
            foreach (KostebekNedeni n in Enum.GetValues(typeof(KostebekNedeni)))
                Assert.IsTrue(t.Var("kostebek.neden." + n), "Eksik: kostebek.neden." + n);
        }

        /// <summary>İngilizce: Türkçesi olan her metnin İngilizcesi de var; boş kalan Türkçeye düşer.</summary>
        /// <summary>Takım adları (motor 0 ve 1 bilir) ve sohbetin adlı kanalları ("sohbet.kanal." + kanal).</summary>
        [Test]
        public void MetinTablosunda_TakimVeKanalAnahtarlariVar()
        {
            string yol = Path.Combine("Assets", "UI", "Resources", "TheLighter", "Metinler.csv");
            var t = MetinTablosu.CsvOku(File.ReadAllText(yol));
            for (int i = 0; i < Oyun.TakimSayisi; i++)
                Assert.IsTrue(t.Var("takim.ad." + i), "Eksik: takim.ad." + i);
            foreach (SohbetKanali k in Enum.GetValues(typeof(SohbetKanali)))
                Assert.IsTrue(t.Var("sohbet.kanal." + k), "Eksik: sohbet.kanal." + k);
        }

        /// <summary>Çakmak Gecesi: her rolün adı ve ne yaptığı, taraflar, kazananlar, yetenek düğmeleri, sohbet kısıtları.</summary>
        [Test]
        public void MetinTablosunda_GeceAnahtarlariVar()
        {
            string yol = Path.Combine("Assets", "UI", "Resources", "TheLighter", "Metinler.csv");
            var t = MetinTablosu.CsvOku(File.ReadAllText(yol));
            foreach (var r in Oyun.GeceRolleri)
            {
                Assert.IsTrue(t.Var("gece.rol." + r), "Eksik: gece.rol." + r);
                Assert.IsTrue(t.Var("gece.rol_aciklama." + r), "Eksik: gece.rol_aciklama." + r);
            }
            foreach (Taraf x in Enum.GetValues(typeof(Taraf)))
                Assert.IsTrue(t.Var("gece.taraf." + x), "Eksik: gece.taraf." + x);
            foreach (GeceKazanan k in Enum.GetValues(typeof(GeceKazanan)))
                Assert.IsTrue(t.Var("gece.kazanan." + k), "Eksik: gece.kazanan." + k);
            foreach (var r in new[] { Rol.Casus, Rol.Susturucu, Rol.Tuzakci, Rol.Temizlikci, Rol.Palyaco, Rol.Vampir, Rol.Kundakci })
                Assert.IsTrue(t.Var("gece.ikinci." + r), "Eksik: gece.ikinci." + r);
            foreach (var r in new[] { Rol.Sorgucu, Rol.Sinayici, Rol.Kuklaci, Rol.Kiskirtici })
            {
                Assert.IsTrue(t.Var("gece.yetenek." + r), "Eksik: gece.yetenek." + r);
                Assert.IsTrue(t.Var("gece.yetenek_ipucu." + r), "Eksik: gece.yetenek_ipucu." + r);
            }
            foreach (var k in new[] { "gece", "olu", "susturuldu", "katil" })
                Assert.IsTrue(t.Var("sohbet.yazamaz." + k), "Eksik: sohbet.yazamaz." + k);
        }

        /// <summary>Casus: kazanan, neden ve tür enum'larından üretilen anahtarlar.</summary>
        [Test]
        public void MetinTablosunda_CasusAnahtarlariVar()
        {
            string yol = Path.Combine("Assets", "UI", "Resources", "TheLighter", "Metinler.csv");
            var t = MetinTablosu.CsvOku(File.ReadAllText(yol));
            foreach (CasusKazanan k in Enum.GetValues(typeof(CasusKazanan)))
                Assert.IsTrue(t.Var("casus.kazanan." + k), "Eksik: casus.kazanan." + k);
            foreach (CasusNedeni n in Enum.GetValues(typeof(CasusNedeni)))
                Assert.IsTrue(t.Var("casus.neden." + n), "Eksik: casus.neden." + n);
            foreach (CasusTuru c in Enum.GetValues(typeof(CasusTuru)))
            {
                Assert.IsTrue(t.Var("casus.tur." + c), "Eksik: casus.tur." + c);
                Assert.IsTrue(t.Var("casus.tur_aciklama." + c), "Eksik: casus.tur_aciklama." + c);
            }
            // Casus ve Çakmak Gecesi'nde rol perdesi "gizli görev" değil "gizli rol" der.
            Assert.IsTrue(t.Var("perde.rol"), "Eksik: perde.rol");
            // Köstebek ve Casus aynı oylama ekranını kullanır: "kostebek." anahtarının "casus." karşılığı da olmalı.
            foreach (var ad in new[] { "kim", "basladi", "sonuc_yanlis", "son_aciklama", "aralik", "oy_aciklama", "bekle" })
            {
                Assert.IsTrue(t.Var("kostebek." + ad), "Eksik: kostebek." + ad);
                Assert.IsTrue(t.Var("casus." + ad), "Eksik: casus." + ad);
            }
        }

        /// <summary>Kullanım şartları kabul ekranı, geri tuşu soruları, paylaşma (tasks/g2-android.md 3, 6).</summary>
        [Test]
        public void MetinTablosunda_TelefonAnahtarlariVar()
        {
            string yol = Path.Combine("Assets", "UI", "Resources", "TheLighter", "Metinler.csv");
            var t = MetinTablosu.CsvOku(File.ReadAllText(yol));
            foreach (var k in new[] { "sartlar.baslik", "sartlar.metin", "sartlar.devam", "sartlar.kabul", "sartlar.kullanim",
                         "sartlar.gizlilik", "sartlar.yakinda", "ayarlar.yasal", "oyun.geri_soru", "oyun.geri_ipucu_elden",
                         "oyun.geri_evet", "oyun.cikis_soru", "oyun.cikis_ipucu", "oyun.cikis_evet", "kart.paylas",
                         "kart.paylas_baslik", "kart.paylas_metin", "kart.paylasilamadi", "kart.play" })
                Assert.IsTrue(t.Var(k), "Eksik: " + k);
        }

        /// <summary>Görünüş yenilemesi: oyun sonu sayaç kartları, mini oyun karşılaşma kartı.</summary>
        [Test]
        public void MetinTablosunda_GorunumAnahtarlariVar()
        {
            string yol = Path.Combine("Assets", "UI", "Resources", "TheLighter", "Metinler.csv");
            var t = MetinTablosu.CsvOku(File.ReadAllText(yol));
            foreach (var k in new[] { "son.sayac_goz", "son.sayac_ates", "son.sayac_kilit", "el.vs" })
                Assert.IsTrue(t.Var(k), "Eksik: " + k);
        }

        [Test]
        public void MetinTablosu_HerMetninIngilizcesiVar()
        {
            string yol = Path.Combine("Assets", "UI", "Resources", "TheLighter", "Metinler.csv");
            string csv = File.ReadAllText(yol);
            var tr = MetinTablosu.CsvOku(csv, MetinTablosu.Turkce, null);
            var en = MetinTablosu.CsvOku(csv, MetinTablosu.Ingilizce, null);
            Assert.That(en.Sayi, Is.EqualTo(tr.Sayi));
            foreach (var satir in csv.Split('\n'))
            {
                int virgul = satir.IndexOf(',');
                if (virgul <= 0) continue;
                string k = satir.Substring(0, virgul);
                if (!tr.Var(k) || k.Contains(" ")) continue;
                if (tr.Al(k).Length > 0) Assert.That(en.Al(k), Is.Not.Empty, "İngilizcesi yok: " + k);
            }
        }

        [Test]
        public void MetinTablosu_BosDilYedektenGelir()
        {
            const string csv = "Key,Turkish(tr),English(en)\na,Merhaba,Hello\nb,Sadece Türkçe,\n";
            var en = MetinTablosu.CsvOku(csv, MetinTablosu.Ingilizce);
            Assert.AreEqual("Hello", en.Al("a"));
            Assert.AreEqual("Sadece Türkçe", en.Al("b"));
            var yok = MetinTablosu.CsvOku("Key,Turkish(tr)\na,Merhaba\n", MetinTablosu.Ingilizce);
            Assert.AreEqual("Merhaba", yok.Al("a"), "dil sütunu hiç yoksa Türkçe");
        }

        /// <summary>Kodda enum adından üretilen anahtarlar ("hata." + kod, "mini.ad." + tür) tabloda var mı.</summary>
        [Test]
        public void MetinTablosunda_EnumAnahtarlariVar()
        {
            string yol = Path.Combine("Assets", "UI", "Resources", "TheLighter", "Metinler.csv");
            Assert.IsTrue(File.Exists(yol), "Bulunamadı: " + yol);
            var t = MetinTablosu.CsvOku(File.ReadAllText(yol));
            foreach (Sonuc k in Enum.GetValues(typeof(Sonuc)))
                Assert.IsTrue(t.Var("hata." + k), "Eksik: hata." + k);
            foreach (MiniOyunTuru m in Enum.GetValues(typeof(MiniOyunTuru)))
            {
                Assert.IsTrue(t.Var("mini.ad." + m), "Eksik: mini.ad." + m);
                Assert.IsTrue(t.Var("mini.kural." + m), "Eksik: mini.kural." + m);
            }

            // S3: enum'a yeni tür eklenirse metni de eklensin (Enes ekler, metin G2'de).
            foreach (OyunModu m in Enum.GetValues(typeof(OyunModu)))
            {
                Assert.IsTrue(t.Var("mod.ad." + m), "Eksik: mod.ad." + m);
                Assert.IsTrue(t.Var("mod.aciklama." + m), "Eksik: mod.aciklama." + m);
            }
            foreach (CezaSeviyesi s in Enum.GetValues(typeof(CezaSeviyesi)))
            {
                Assert.IsTrue(t.Var("ceza.seviye." + s), "Eksik: ceza.seviye." + s);
                Assert.IsTrue(t.Var("ceza.seviye_aciklama." + s), "Eksik: ceza.seviye_aciklama." + s);
            }
            foreach (CezaTuru c in Enum.GetValues(typeof(CezaTuru)))
            {
                Assert.IsTrue(t.Var("ceza.tur." + c), "Eksik: ceza.tur." + c);
                if (c != CezaTuru.Sesli) Assert.IsTrue(t.Var("ceza.metin." + c), "Eksik: ceza.metin." + c);
            }
            foreach (CekimNedeni n in Enum.GetValues(typeof(CekimNedeni)))
                Assert.IsTrue(t.Var("ceza.neden." + n), "Eksik: ceza.neden." + n);
            foreach (IsiSeviyesi i in Enum.GetValues(typeof(IsiSeviyesi)))
                Assert.IsTrue(t.Var("isi." + i), "Eksik: isi." + i);
            foreach (KaosKurali k in Enum.GetValues(typeof(KaosKurali)))
            {
                Assert.IsTrue(t.Var("kaos.ad." + k), "Eksik: kaos.ad." + k);
                Assert.IsTrue(t.Var("kaos.aciklama." + k), "Eksik: kaos.aciklama." + k);
            }
            foreach (Zorluk z in Enum.GetValues(typeof(Zorluk)))
                Assert.IsTrue(t.Var("zorluk." + z), "Eksik: zorluk." + z);
            foreach (GorevTuru g in Enum.GetValues(typeof(GorevTuru)))
                Assert.IsTrue(t.Var("gorev.tur." + g), "Eksik: gorev.tur." + g);
            foreach (UnvanTuru u in Enum.GetValues(typeof(UnvanTuru)))
            {
                Assert.IsTrue(t.Var("unvan.ad." + u), "Eksik: unvan.ad." + u);
                Assert.IsTrue(t.Var("unvan.aciklama." + u), "Eksik: unvan.aciklama." + u);
            }
        }

        [Test]
        public void CsvOkunur()
        {
            string csv = "﻿Key,Turkish(tr)\r\nbir,Merhaba\r\niki,\"Virgül, tırnak \"\"x\"\" ve\nsatır\"\r\nuc,{0} {1}\r\n# yorum,yok\r\n";
            var t = MetinTablosu.CsvOku(csv);
            Assert.AreEqual(3, t.Sayi);
            Assert.AreEqual("Merhaba", t.Al("bir"));
            Assert.AreEqual("Virgül, tırnak \"x\" ve\nsatır", t.Al("iki"));
            Assert.AreEqual("Ali Ayşe'ye", t.Al("uc", "Ali", "Ayşe'ye"));
            Assert.AreEqual("[yok]", t.Al("yok"));
        }
    }
}
