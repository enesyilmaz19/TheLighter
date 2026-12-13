using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TheLighter.Istemci
{
    /// <summary>
    /// Konfeti patlaması: ifşa anında ve oyun sonunda. Renkli kâğıtlar ekranın ortasından fırlar, dönerek düşer,
    /// birkaç saniyede söner ve kendini siler. Her şeyin üstünde, dokunmaya kapalı, düzeni etkilemez.
    /// </summary>
    public static class Konfeti
    {
        sealed class Parca
        {
            public VisualElement Oge;
            public float X, Y, Vx, Vy, Aci, Donus, Salinim, Faz;
        }

        const float Omur = 3.2f;
        const float Yercekimi = 1.35f; // ekran yüksekliği / sn²

        static readonly Color[] Renkler =
        {
            new Color32(0xFF, 0xD5, 0x4A, 0xFF), new Color32(0xFF, 0x8A, 0x1F, 0xFF), new Color32(0xFF, 0x5A, 0x5F, 0xFF),
            new Color32(0x8B, 0x6B, 0xFF, 0xFF), new Color32(0x4E, 0xCD, 0xC4, 0xFF), new Color32(0x06, 0xD6, 0xA0, 0xFF),
            new Color32(0xF1, 0x5B, 0xB5, 0xFF), new Color32(0xFF, 0xFF, 0xFF, 0xFF),
        };

        /// <summary>Konfetinin çizileceği katman (Uygulama açılışta verir: bütün ekranın kökü).</summary>
        public static VisualElement Katman { get; set; }

        /// <param name="x">Patlamanın yeri, ekran genişliğine oranla.</param>
        /// <param name="y">Patlamanın yeri, ekran yüksekliğine oranla.</param>
        public static void Patlat(int adet = 80, float x = 0.5f, float y = 0.4f)
        {
            if (Katman == null || Katman.panel == null) return;
            var kap = new VisualElement();
            kap.AddToClassList("konfeti");
            kap.pickingMode = PickingMode.Ignore;
            Katman.Add(kap);

            var r = new System.Random();
            var parcalar = new List<Parca>();
            for (int i = 0; i < adet; i++)
            {
                var p = new Parca { Oge = new VisualElement() };
                p.Oge.AddToClassList("konfeti-parca");
                p.Oge.pickingMode = PickingMode.Ignore;
                bool yuvarlak = r.NextDouble() < 0.25;
                float en = yuvarlak ? 16f : 14f + (float)r.NextDouble() * 12f;
                float boy = yuvarlak ? 16f : 22f + (float)r.NextDouble() * 14f;
                p.Oge.style.width = en;
                p.Oge.style.height = boy;
                if (yuvarlak)
                    p.Oge.style.borderTopLeftRadius = p.Oge.style.borderTopRightRadius =
                        p.Oge.style.borderBottomLeftRadius = p.Oge.style.borderBottomRightRadius = 8f;
                p.Oge.style.backgroundColor = Renkler[r.Next(Renkler.Length)];
                // Yukarı ve yanlara doğru bir yelpaze.
                double aci = (-90.0 + (r.NextDouble() * 2 - 1) * 70.0) * Mathf.Deg2Rad;
                float hiz = 0.7f + (float)r.NextDouble() * 0.9f;
                p.X = x;
                p.Y = y;
                p.Vx = (float)System.Math.Cos(aci) * hiz * 0.55f;
                p.Vy = (float)System.Math.Sin(aci) * hiz;
                p.Aci = (float)r.NextDouble() * 360f;
                p.Donus = ((float)r.NextDouble() * 2f - 1f) * 540f;
                p.Salinim = 0.02f + (float)r.NextDouble() * 0.03f;
                p.Faz = (float)r.NextDouble() * 6.28f;
                parcalar.Add(p);
                kap.Add(p.Oge);
            }

            float onceki = Time.realtimeSinceStartup;
            float yas = 0f;
            bool bitti = false;
            kap.schedule.Execute(() =>
            {
                if (bitti) return;
                float simdi = Time.realtimeSinceStartup;
                float dt = Mathf.Clamp(simdi - onceki, 0f, 0.05f);
                onceki = simdi;
                yas += dt;
                float w = kap.resolvedStyle.width, h = kap.resolvedStyle.height;
                if (float.IsNaN(w) || float.IsNaN(h) || w <= 0f || h <= 0f) return;
                float sonme = Mathf.Clamp01((Omur - yas) / 0.8f);
                foreach (var p in parcalar)
                {
                    p.Vy += Yercekimi * dt;
                    // Hava direnci: kâğıt hızlanmaz, süzülür.
                    p.Vx *= 1f - 1.2f * dt;
                    if (p.Vy > 0.32f) p.Vy = 0.32f;
                    p.X += p.Vx * dt + Mathf.Sin(p.Faz + yas * 6f) * p.Salinim * dt;
                    p.Y += p.Vy * dt;
                    p.Aci += p.Donus * dt;
                    p.Oge.style.translate = new Translate(p.X * w, p.Y * h);
                    p.Oge.style.rotate = new Rotate(new Angle(p.Aci, AngleUnit.Degree));
                    p.Oge.style.opacity = sonme;
                }
                if (yas >= Omur)
                {
                    bitti = true;
                    kap.RemoveFromHierarchy();
                }
            }).Every(16).Until(() => bitti);
        }
    }
}
