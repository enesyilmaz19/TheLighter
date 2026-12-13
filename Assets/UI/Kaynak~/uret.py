# -*- coding: utf-8 -*-
"""
TheLighter arayüz görsellerini üretir (Unity bu klasörü görmez: adı "~" ile bitiyor).

    pip install cairocffi cairosvg fonttools pillow
    python3 uret.py [Baloo2[wght].ttf]

Çıktı: Assets/UI/Resources/TheLighter/Gorsel/*.png (ve font verilirse Yazi/*.ttf).
Font: Baloo 2 (SIL OFL 1.1, github.com/google/fonts/tree/main/ofl/baloo2), değişken fonttan iki ağırlık,
sadece Latin + Türkçe harfler, satır aralığı Latin'e göre. İkonlar: Material Symbols Rounded (Apache 2.0, ikon/*.svg).
Logo, avatarlar, zarlar, taş-kağıt-makas ve arka planlar burada çiziliyor (bizim).
"""
import io
import math
import os
import random
import re
import sys

import cairocffi as cairo
import cairosvg
from fontTools.pens.basePen import BasePen
from fontTools.ttLib import TTFont

BURASI = os.path.dirname(os.path.abspath(__file__))
UI = os.path.dirname(BURASI)
GORSEL = os.path.join(UI, "Resources", "TheLighter", "Gorsel")
YAZI = os.path.join(UI, "Resources", "TheLighter", "Yazi")

KOYU = (0x24, 0x10, 0x30)  # çizgi ve göz rengi (koyu mor)


def hex2(c, a=1.0):
    c = c.lstrip("#")
    return (int(c[0:2], 16) / 255, int(c[2:4], 16) / 255, int(c[4:6], 16) / 255, a)


def yuzey(w, h):
    s = cairo.ImageSurface(cairo.FORMAT_ARGB32, w, h)
    return s, cairo.Context(s)


def kaydet(s, ad):
    yol = os.path.join(GORSEL, ad + ".png")
    s.write_to_png(yol)
    print("  ", ad, s.get_width(), "x", s.get_height())


def yuvarlak_dikdortgen(ctx, x, y, w, h, r):
    ctx.new_sub_path()
    ctx.arc(x + w - r, y + r, r, -math.pi / 2, 0)
    ctx.arc(x + w - r, y + h - r, r, 0, math.pi / 2)
    ctx.arc(x + r, y + h - r, r, math.pi / 2, math.pi)
    ctx.arc(x + r, y + r, r, math.pi, 3 * math.pi / 2)
    ctx.close_path()


# ---------------------------------------------------------------- arka planlar

def arka(ad, ust, orta, alt, isik, isik_a, isik2, isik2_a, desen_a):
    w, h = 720, 1280
    s, c = yuzey(w, h)
    g = cairo.LinearGradient(0, 0, 0, h)
    g.add_color_stop_rgb(0, *hex2(ust)[:3])
    g.add_color_stop_rgb(0.5, *hex2(orta)[:3])
    g.add_color_stop_rgb(1, *hex2(alt)[:3])
    c.set_source(g)
    c.paint()
    # Üstte sıcak (ya da ay) ışığı
    r = cairo.RadialGradient(w * 0.5, h * 0.12, 0, w * 0.5, h * 0.12, w * 0.95)
    r.add_color_stop_rgba(0, *hex2(isik, isik_a))
    r.add_color_stop_rgba(0.45, *hex2(isik, isik_a * 0.35))
    r.add_color_stop_rgba(1, *hex2(isik, 0))
    c.set_source(r)
    c.paint()
    # Altta ikinci renk
    r = cairo.RadialGradient(w * 0.15, h * 0.92, 0, w * 0.15, h * 0.92, w * 0.9)
    r.add_color_stop_rgba(0, *hex2(isik2, isik2_a))
    r.add_color_stop_rgba(1, *hex2(isik2, 0))
    c.set_source(r)
    c.paint()
    # Çapraz ince şeritler (parti duvar kâğıdı gibi), çok soluk
    c.save()
    c.translate(w / 2, h / 2)
    c.rotate(-math.pi / 7)
    c.set_source_rgba(1, 1, 1, desen_a)
    for i in range(-30, 31):
        c.rectangle(i * 56, -h, 22, 2 * h)
    c.fill()
    c.restore()
    # Kenarlar karanlık
    v = cairo.RadialGradient(w / 2, h * 0.45, h * 0.35, w / 2, h * 0.45, h * 0.85)
    v.add_color_stop_rgba(0, 0, 0, 0, 0)
    v.add_color_stop_rgba(1, 0, 0, 0, 0.55)
    c.set_source(v)
    c.paint()
    kaydet(s, ad)


def isinlar():
    """Logonun arkasında yavaşça dönen ışık huzmeleri (beyaz, saydam; USS'te boyanır)."""
    n = 1024
    s, c = yuzey(n, n)
    cx = cy = n / 2
    adet = 18
    for i in range(adet):
        a0 = i * 2 * math.pi / adet
        a1 = a0 + math.pi / adet
        c.move_to(cx, cy)
        c.arc(cx, cy, n / 2, a0, a1)
        c.close_path()
    c.clip()
    r = cairo.RadialGradient(cx, cy, 0, cx, cy, n / 2)
    r.add_color_stop_rgba(0, 1, 1, 1, 0.55)
    r.add_color_stop_rgba(0.5, 1, 1, 1, 0.22)
    r.add_color_stop_rgba(1, 1, 1, 1, 0)
    c.set_source(r)
    c.paint()
    kaydet(s, "isinlar")


# ---------------------------------------------------------------- düğme ve kart degradeleri

def serit(ad, ust, alt, parlak=0.22):
    """8x128 dikey degrade: düğmenin yüzü. Üst yarıda hafif parlama."""
    w, h = 8, 128
    s, c = yuzey(w, h)
    g = cairo.LinearGradient(0, 0, 0, h)
    g.add_color_stop_rgb(0, *hex2(ust)[:3])
    g.add_color_stop_rgb(1, *hex2(alt)[:3])
    c.set_source(g)
    c.paint()
    if parlak > 0:
        g = cairo.LinearGradient(0, 0, 0, h)
        g.add_color_stop_rgba(0, 1, 1, 1, parlak)
        g.add_color_stop_rgba(0.46, 1, 1, 1, parlak * 0.55)
        g.add_color_stop_rgba(0.5, 1, 1, 1, 0)
        g.add_color_stop_rgba(1, 1, 1, 1, 0)
        c.set_source(g)
        c.paint()
    kaydet(s, ad)


# ---------------------------------------------------------------- avatar

def govde():
    """Avatarın gövdesi: beyaz-gri gölgeli daire. Oyuncunun rengiyle boyanır (beyaz = renk, gri = koyusu)."""
    n = 256
    s, c = yuzey(n, n)
    cx = cy = n / 2
    R = 118
    c.arc(cx, cy, R, 0, 2 * math.pi)
    c.clip()
    r = cairo.RadialGradient(cx - 40, cy - 50, 10, cx, cy, R * 1.15)
    r.add_color_stop_rgb(0, 1, 1, 1)
    r.add_color_stop_rgb(0.6, 0.93, 0.93, 0.93)
    r.add_color_stop_rgb(1, 0.72, 0.72, 0.72)
    c.set_source(r)
    c.paint()
    # Alt kenarda koyu şerit: gövdenin "dudağı"
    c.arc(cx, cy + 16, R, 0, 2 * math.pi)
    c.set_fill_rule(cairo.FILL_RULE_EVEN_ODD)
    c.rectangle(0, 0, n, n)
    c.set_source_rgba(0.62, 0.62, 0.62, 1)
    c.fill()
    kaydet(s, "avatar-govde")


def goz(c, x, y, rx, ry, bak=(0, 0)):
    c.save()
    c.translate(x, y)
    c.scale(rx, ry)
    c.arc(0, 0, 1, 0, 2 * math.pi)
    c.restore()
    c.set_source_rgb(1, 1, 1)
    c.fill_preserve()
    c.set_source_rgba(*[k / 255 for k in KOYU], 1)
    c.set_line_width(5)
    c.stroke()
    # bebek
    c.arc(x + bak[0] * rx * 0.35, y + bak[1] * ry * 0.3 + ry * 0.12, rx * 0.55, 0, 2 * math.pi)
    c.set_source_rgba(*[k / 255 for k in KOYU], 1)
    c.fill()
    c.arc(x + bak[0] * rx * 0.35 - rx * 0.2, y + bak[1] * ry * 0.3 - ry * 0.12, rx * 0.2, 0, 2 * math.pi)
    c.set_source_rgb(1, 1, 1)
    c.fill()


def yanak(c, x, y):
    c.save()
    c.translate(x, y)
    c.scale(20, 12)
    c.arc(0, 0, 1, 0, 2 * math.pi)
    c.restore()
    c.set_source_rgba(1, 0.35, 0.45, 0.35)
    c.fill()


def koyu(c, a=1.0):
    c.set_source_rgba(KOYU[0] / 255, KOYU[1] / 255, KOYU[2] / 255, a)


def yuz(no):
    """Avatar yüzleri (boyanmaz): kontur, parlama ve yüz. Her oyuncu rengine göre biri."""
    n = 256
    s, c = yuzey(n, n)
    cx = cy = n / 2
    R = 118
    # parlama (sol üstte beyaz hilal)
    c.save()
    c.arc(cx, cy, R - 10, 0, 2 * math.pi)
    c.clip()
    c.save()
    c.translate(cx - 38, cy - 62)
    c.scale(56, 30)
    c.arc(0, 0, 1, 0, 2 * math.pi)
    c.restore()
    c.set_source_rgba(1, 1, 1, 0.38)
    c.fill()
    c.restore()

    c.set_line_cap(cairo.LINE_CAP_ROUND)
    c.set_line_join(cairo.LINE_JOIN_ROUND)
    ey = cy - 6
    if no == 0:  # mutlu
        goz(c, cx - 36, ey, 22, 27)
        goz(c, cx + 36, ey, 22, 27)
        koyu(c)
        c.set_line_width(10)
        c.arc(cx, cy + 22, 34, math.radians(25), math.radians(155))
        c.stroke()
        yanak(c, cx - 66, cy + 30)
        yanak(c, cx + 66, cy + 30)
    elif no == 1:  # kahkaha: kapalı gözler, kocaman ağız
        koyu(c)
        c.set_line_width(10)
        c.arc(cx - 38, ey + 8, 18, math.radians(200), math.radians(340))
        c.stroke()
        c.arc(cx + 38, ey + 8, 18, math.radians(200), math.radians(340))
        c.stroke()
        c.move_to(cx - 46, cy + 18)
        c.curve_to(cx - 40, cy + 82, cx + 40, cy + 82, cx + 46, cy + 18)
        c.close_path()
        koyu(c)
        c.fill_preserve()
        c.save()
        c.clip()
        c.arc(cx, cy + 74, 26, 0, 2 * math.pi)
        c.set_source_rgb(1, 0.42, 0.5)
        c.fill()
        c.restore()
        yanak(c, cx - 70, cy + 24)
        yanak(c, cx + 70, cy + 24)
    elif no == 2:  # göz kırpan
        goz(c, cx - 36, ey, 22, 27)
        koyu(c)
        c.set_line_width(10)
        c.move_to(cx + 20, ey + 4)
        c.curve_to(cx + 30, ey - 6, cx + 46, ey - 6, cx + 56, ey + 4)
        c.stroke()
        c.move_to(cx - 30, cy + 34)
        c.curve_to(cx - 10, cy + 54, cx + 20, cy + 50, cx + 38, cy + 26)
        c.stroke()
        yanak(c, cx + 66, cy + 30)
    elif no == 3:  # şaşkın
        goz(c, cx - 36, ey - 4, 24, 30, (0, -0.4))
        goz(c, cx + 36, ey - 4, 24, 30, (0, -0.4))
        koyu(c)
        c.save()
        c.translate(cx, cy + 46)
        c.scale(16, 20)
        c.arc(0, 0, 1, 0, 2 * math.pi)
        c.restore()
        c.fill()
        c.set_line_width(8)
        c.move_to(cx - 56, ey - 46)
        c.line_to(cx - 22, ey - 54)
        c.stroke()
        c.move_to(cx + 22, ey - 54)
        c.line_to(cx + 56, ey - 46)
        c.stroke()
    elif no == 4:  # havalı: güneş gözlüğü
        koyu(c)
        yuvarlak_dikdortgen(c, cx - 78, ey - 24, 70, 44, 16)
        c.fill()
        yuvarlak_dikdortgen(c, cx + 8, ey - 24, 70, 44, 16)
        c.fill()
        c.set_line_width(10)
        c.move_to(cx - 12, ey - 12)
        c.line_to(cx + 12, ey - 12)
        c.stroke()
        c.set_source_rgba(1, 1, 1, 0.55)
        c.set_line_width(6)
        c.move_to(cx - 64, ey - 12)
        c.line_to(cx - 48, ey - 12)
        c.stroke()
        c.move_to(cx + 22, ey - 12)
        c.line_to(cx + 38, ey - 12)
        c.stroke()
        koyu(c)
        c.set_line_width(10)
        c.move_to(cx - 24, cy + 40)
        c.curve_to(cx - 4, cy + 50, cx + 22, cy + 46, cx + 40, cy + 30)
        c.stroke()
    else:  # dil çıkaran, yana bakan
        goz(c, cx - 36, ey, 22, 27, (0.8, 0))
        goz(c, cx + 36, ey, 22, 27, (0.8, 0))
        koyu(c)
        c.set_line_width(10)
        c.move_to(cx - 34, cy + 30)
        c.curve_to(cx - 14, cy + 44, cx + 14, cy + 44, cx + 34, cy + 30)
        c.stroke()
        c.move_to(cx + 2, cy + 38)
        c.curve_to(cx + 2, cy + 70, cx + 34, cy + 70, cx + 32, cy + 36)
        c.close_path()
        c.set_source_rgb(1, 0.42, 0.5)
        c.fill_preserve()
        koyu(c)
        c.set_line_width(6)
        c.stroke()
        yanak(c, cx - 66, cy + 28)

    # dış kontur
    c.arc(cx, cy, R - 3, 0, 2 * math.pi)
    koyu(c, 0.85)
    c.set_line_width(7)
    c.stroke()
    kaydet(s, "avatar-yuz-%d" % no)


# ---------------------------------------------------------------- zar ve taş-kağıt-makas

def zar(sayi):
    n = 200
    s, c = yuzey(n, n)
    # gövde ve alt dudak
    yuvarlak_dikdortgen(c, 14, 22, n - 28, n - 32, 34)
    c.set_source_rgb(0.78, 0.74, 0.86)
    c.fill()
    yuvarlak_dikdortgen(c, 14, 12, n - 28, n - 40, 34)
    g = cairo.LinearGradient(0, 12, 0, n - 28)
    g.add_color_stop_rgb(0, 1, 1, 1)
    g.add_color_stop_rgb(1, 0.92, 0.9, 0.97)
    c.set_source(g)
    c.fill_preserve()
    koyu(c, 0.9)
    c.set_line_width(6)
    c.stroke()
    yuvarlak_dikdortgen(c, 14, 12, n - 28, n - 32 + 10, 34)
    koyu(c, 0.9)
    c.set_line_width(6)
    c.stroke()
    m = n / 2
    ust = 12 + (n - 40) / 2
    d = 40
    yerler = {
        1: [(0, 0)],
        2: [(-1, -1), (1, 1)],
        3: [(-1, -1), (0, 0), (1, 1)],
        4: [(-1, -1), (1, -1), (-1, 1), (1, 1)],
        5: [(-1, -1), (1, -1), (0, 0), (-1, 1), (1, 1)],
        6: [(-1, -1), (1, -1), (-1, 0), (1, 0), (-1, 1), (1, 1)],
    }[sayi]
    for (x, y) in yerler:
        c.arc(m + x * d, ust + y * d, 15 if sayi != 1 else 22, 0, 2 * math.pi)
        if sayi == 1:
            c.set_source_rgb(0.95, 0.27, 0.32)
        else:
            koyu(c)
        c.fill()
    kaydet(s, "zar-%d" % sayi)


def tas():
    n = 256
    s, c = yuzey(n, n)
    noktalar = [(40, 150), (52, 96), (96, 60), (150, 52), (198, 80), (222, 132), (210, 184), (160, 212), (96, 214), (54, 194)]
    def yol(dx=0, dy=0):
        c.move_to(noktalar[0][0] + dx, noktalar[0][1] + dy)
        for i in range(len(noktalar)):
            p0 = noktalar[i]
            p1 = noktalar[(i + 1) % len(noktalar)]
            mx, my = (p0[0] + p1[0]) / 2, (p0[1] + p1[1]) / 2
            c.curve_to(p0[0] + dx, p0[1] + dy, p0[0] + dx, p0[1] + dy, mx + dx, my + dy)
        c.close_path()
    yol(0, 10)
    koyu(c, 0.35)
    c.fill()
    yol()
    g = cairo.LinearGradient(60, 50, 200, 220)
    g.add_color_stop_rgb(0, 0.78, 0.8, 0.88)
    g.add_color_stop_rgb(1, 0.45, 0.47, 0.58)
    c.set_source(g)
    c.fill_preserve()
    koyu(c)
    c.set_line_width(8)
    c.set_line_join(cairo.LINE_JOIN_ROUND)
    c.stroke()
    c.set_source_rgba(1, 1, 1, 0.5)
    c.save()
    c.translate(110, 92)
    c.rotate(-0.5)
    c.scale(40, 16)
    c.arc(0, 0, 1, 0, 2 * math.pi)
    c.restore()
    c.fill()
    koyu(c, 0.55)
    c.set_line_width(6)
    c.set_line_cap(cairo.LINE_CAP_ROUND)
    c.move_to(160, 150)
    c.line_to(176, 170)
    c.line_to(170, 188)
    c.stroke()
    c.move_to(96, 170)
    c.line_to(112, 178)
    c.stroke()
    kaydet(s, "tas")


def kagit():
    n = 256
    s, c = yuzey(n, n)
    c.translate(n / 2, n / 2)
    c.rotate(-0.12)
    w, h = 150, 190
    x, y = -w / 2, -h / 2
    k = 44
    def yol(dx=0, dy=0):
        c.move_to(x + dx, y + dy)
        c.line_to(x + w - k + dx, y + dy)
        c.line_to(x + w + dx, y + k + dy)
        c.line_to(x + w + dx, y + h + dy)
        c.line_to(x + dx, y + h + dy)
        c.close_path()
    yol(0, 10)
    koyu(c, 0.35)
    c.fill()
    yol()
    c.set_source_rgb(1, 1, 1)
    c.fill_preserve()
    koyu(c)
    c.set_line_width(8)
    c.set_line_join(cairo.LINE_JOIN_ROUND)
    c.stroke()
    c.set_source_rgb(0.55, 0.72, 1)
    c.set_line_width(7)
    c.set_line_cap(cairo.LINE_CAP_ROUND)
    for i in range(5):
        yy = y + 62 + i * 26
        c.move_to(x + 26, yy)
        c.line_to(x + w - 26 - (30 if i == 4 else 0), yy)
        c.stroke()
    c.move_to(x + w - k, y)
    c.line_to(x + w - k, y + k)
    c.line_to(x + w, y + k)
    c.close_path()
    c.set_source_rgb(0.86, 0.86, 0.93)
    c.fill_preserve()
    koyu(c)
    c.set_line_width(8)
    c.stroke()
    kaydet(s, "kagit")


def makas():
    n = 256
    s, c = yuzey(n, n)
    c.set_line_join(cairo.LINE_JOIN_ROUND)
    c.set_line_cap(cairo.LINE_CAP_ROUND)
    cx, cy = 128, 128

    def bicak(aci):
        c.save()
        c.translate(cx, cy)
        c.rotate(aci)
        c.move_to(-16, 8)
        c.curve_to(-20, -50, -10, -90, 0, -114)
        c.curve_to(8, -92, 18, -50, 16, 8)
        c.close_path()
        g = cairo.LinearGradient(-18, 0, 18, 0)
        g.add_color_stop_rgb(0, 0.97, 0.98, 1)
        g.add_color_stop_rgb(0.5, 0.86, 0.88, 0.95)
        g.add_color_stop_rgb(1, 0.6, 0.64, 0.78)
        c.set_source(g)
        c.fill_preserve()
        koyu(c)
        c.set_line_width(7)
        c.stroke()
        c.restore()

    def sap(aci):
        c.save()
        c.translate(cx, cy)
        c.rotate(aci)
        # boyun
        c.move_to(0, 0)
        c.line_to(0, 40)
        koyu(c)
        c.set_line_width(26)
        c.stroke()
        c.move_to(0, 0)
        c.line_to(0, 40)
        c.set_source_rgb(1, 0.4, 0.35)
        c.set_line_width(14)
        c.stroke()
        # halka: koyu kalın çizgi, üstüne kırmızı ince çizgi
        def elips():
            c.save()
            c.translate(0, 74)
            c.scale(28, 34)
            c.arc(0, 0, 1, 0, 2 * math.pi)
            c.restore()
        elips()
        koyu(c)
        c.set_line_width(30)
        c.stroke()
        elips()
        c.set_source_rgb(1, 0.4, 0.35)
        c.set_line_width(16)
        c.stroke()
        c.restore()

    sap(math.radians(28))
    sap(math.radians(-28))
    bicak(math.radians(18))
    bicak(math.radians(-18))
    c.arc(cx, cy, 12, 0, 2 * math.pi)
    c.set_source_rgb(1, 0.82, 0.35)
    c.fill_preserve()
    koyu(c)
    c.set_line_width(6)
    c.stroke()
    kaydet(s, "makas")


# ---------------------------------------------------------------- logo

class CairoPen(BasePen):
    def __init__(self, glyphSet, ctx, x, y, olcek):
        super().__init__(glyphSet)
        self.c, self.x, self.y, self.o = ctx, x, y, olcek

    def p(self, pt):
        return (self.x + pt[0] * self.o, self.y - pt[1] * self.o)

    def _moveTo(self, pt):
        self.c.move_to(*self.p(pt))

    def _lineTo(self, pt):
        self.c.line_to(*self.p(pt))

    def _curveToOne(self, p1, p2, p3):
        self.c.curve_to(*self.p(p1), *self.p(p2), *self.p(p3))

    def _closePath(self):
        self.c.close_path()


class KonturSayar(BasePen):
    """Bir harfin konturlarını ayrı ayrı toplar (i'nin noktasını ayırmak için)."""
    def __init__(self, glyphSet):
        super().__init__(glyphSet)
        self.konturlar = []
        self.k = None

    def _moveTo(self, pt):
        self.k = [("m", pt)]

    def _lineTo(self, pt):
        self.k.append(("l", pt))

    def _curveToOne(self, p1, p2, p3):
        self.k.append(("c", p1, p2, p3))

    def _closePath(self):
        self.konturlar.append(self.k)
        self.k = None

    _endPath = _closePath


def alev_yolu(c, x, y, b):
    """Küçük alev: (x, y) alevin dibi, b boyu."""
    c.move_to(x, y)
    c.curve_to(x - b * 0.42, y - b * 0.02, x - b * 0.42, y - b * 0.5, x - b * 0.06, y - b)
    c.curve_to(x + b * 0.02, y - b * 0.7, x + b * 0.2, y - b * 0.62, x + b * 0.24, y - b * 0.72)
    c.curve_to(x + b * 0.46, y - b * 0.42, x + b * 0.4, y - b * 0.02, x, y)
    c.close_path()


def logo(font_yolu, metin="TheLighter"):
    f = TTFont(font_yolu)
    gs = f.getGlyphSet()
    cmap = f.getBestCmap()
    hmtx = f["hmtx"]
    upm = f["head"].unitsPerEm
    boy = 300  # harf boyu (piksel / em)
    o = boy / upm
    harfler = [cmap[ord(ch)] for ch in metin]
    genislik = sum(hmtx[g][0] for g in harfler) * o
    W, H = int(genislik + 120), 400
    s, c = yuzey(W, H)
    taban = 285
    x0 = 60

    def harf_yolu(dy=0, i_noktasiz=True):
        x = x0
        nokta = None
        for ch, g in zip(metin, harfler):
            if ch == "i" and i_noktasiz:
                ks = KonturSayar(gs)
                gs[g].draw(ks)
                # Noktası: en yüksekteki kontur
                def ust(k):
                    return max(pt[1] for parca in k for pt in parca[1:])
                ks.konturlar.sort(key=ust)
                pen = CairoPen(gs, c, x, taban + dy, o)
                for k in ks.konturlar[:-1]:
                    for parca in k:
                        if parca[0] == "m":
                            pen.moveTo(parca[1])
                        elif parca[0] == "l":
                            pen.lineTo(parca[1])
                        else:
                            pen.curveTo(parca[1], parca[2], parca[3])
                    pen.closePath()
                n = ks.konturlar[-1]
                xs = [pt[0] for parca in n for pt in parca[1:]]
                ys = [pt[1] for parca in n for pt in parca[1:]]
                nokta = (x + (min(xs) + max(xs)) / 2 * o, taban - min(ys) * o, (max(ys) - min(ys)) * o)
            else:
                gs[g].draw(CairoPen(gs, c, x, taban + dy, o))
            x += hmtx[g][0] * o
        return nokta

    # 1) Kalın gölge / derinlik (aşağı doğru)
    for dy in range(22, 0, -2):
        harf_yolu(dy)
        c.set_source_rgb(0.36, 0.1, 0.04)
        c.fill()
    # 2) Dış kontur
    nokta = harf_yolu(14)
    c.set_source_rgb(0.16, 0.05, 0.03)
    c.set_line_width(30)
    c.set_line_join(cairo.LINE_JOIN_ROUND)
    c.stroke()
    harf_yolu(0)
    c.set_line_width(30)
    c.stroke()
    # 3) Dolgu: sarıdan turuncuya
    harf_yolu(0)
    g = cairo.LinearGradient(0, taban - 230, 0, taban + 10)
    g.add_color_stop_rgb(0, 1.0, 0.96, 0.55)
    g.add_color_stop_rgb(0.45, 1.0, 0.76, 0.2)
    g.add_color_stop_rgb(1, 1.0, 0.42, 0.1)
    c.set_source(g)
    c.fill()
    # 4) Üst parlama
    c.save()
    harf_yolu(0)
    c.clip()
    c.rectangle(0, 0, W, taban - 150)
    c.set_source_rgba(1, 1, 1, 0.28)
    c.fill()
    c.restore()
    # 5) i'nin noktası yerine alev
    if nokta:
        x, ust_y, h = nokta
        b = h * 2.1
        dip = ust_y + h * 0.15
        alev_yolu(c, x, dip, b)
        c.set_source_rgb(0.16, 0.05, 0.03)
        c.set_line_width(22)
        c.stroke_preserve()
        g = cairo.LinearGradient(0, dip - b, 0, dip)
        g.add_color_stop_rgb(0, 1, 0.9, 0.3)
        g.add_color_stop_rgb(1, 1, 0.35, 0.08)
        c.set_source(g)
        c.fill()
        alev_yolu(c, x + b * 0.02, dip - b * 0.04, b * 0.55)
        c.set_source_rgb(1, 0.95, 0.65)
        c.fill()
    kaydet(s, "logo")


# ---------------------------------------------------------------- ikonlar (Material Symbols)

IKONLAR = {
    # dosya adı: Material Symbols adı
    "ikon-goz": "visibility",
    "ikon-ates": "local_fire_department",
    "ikon-kilit": "lock",
    "ikon-kupa": "emoji_events",
    "ikon-kalp": "favorite",
    "ikon-menu": "menu",
    "ikon-sohbet": "chat",
    "ikon-ayar": "settings",
    "ikon-yildiz": "star",
    "ikon-telefon": "smartphone",
    "ikon-dunya": "public",
    "ikon-soru": "help",
    "ikon-cikis": "logout",
    "ikon-kurukafa": "skull",
    "ikon-madalya": "military_tech",
    "ikon-kisi-ekle": "person_add",
    "ikon-tamam": "check",
}


def ikonlar():
    for ad, kaynak in IKONLAR.items():
        svg = open(os.path.join(BURASI, "ikon", kaynak + ".svg"), encoding="utf-8").read()
        svg = re.sub(r"<svg ", '<svg fill="#FFFFFF" ', svg, count=1)
        png = cairosvg.svg2png(bytestring=svg.encode("utf-8"), output_width=128, output_height=128)
        open(os.path.join(GORSEL, ad + ".png"), "wb").write(png)
        print("  ", ad)


# ---------------------------------------------------------------- font

def fontlar(degisken):
    from fontTools import subset
    from fontTools.varLib import instancer
    harfler = list(range(0x20, 0x7F)) + list(range(0xA0, 0x180)) + list(range(0x2010, 0x2050)) + [
        0x20AC, 0x20BA, 0x2122, 0x2190, 0x2191, 0x2192, 0x2193, 0x2212, 0x00D7, 0x25CF, 0x2605, 0x2606, 0x2713, 0x2717]
    for agirlik, ad in [(800, "Baloo2-ExtraBold"), (600, "Baloo2-SemiBold")]:
        f = TTFont(degisken)
        f = instancer.instantiateVariableFont(f, {"wght": agirlik}, updateFontNames=True)
        se = subset.Options()
        se.layout_features = ["kern", "liga", "calt", "locl", "mark", "mkmk", "ccmp"]
        se.name_IDs = ["*"]
        se.name_languages = ["*"]
        se.notdef_outline = True
        alt = subset.Subsetter(se)
        alt.populate(unicodes=harfler)
        alt.subset(f)
        # Baloo 2'nin satır yüksekliği Devanagari için çok geniş (1.6 em): Latin'e göre sıkılaştır (1.25 em),
        # yoksa Unity'de her yazı satırı gereğinden uzun olur.
        f["hhea"].ascent, f["hhea"].descent, f["hhea"].lineGap = 950, -300, 0
        f["OS/2"].sTypoAscender, f["OS/2"].sTypoDescender, f["OS/2"].sTypoLineGap = 950, -300, 0
        f.save(os.path.join(YAZI, ad + ".ttf"))
        print("  ", ad)


if __name__ == "__main__":
    random.seed(7)
    os.makedirs(GORSEL, exist_ok=True)
    if len(sys.argv) > 1:
        fontlar(sys.argv[1])
    arka("arka", "#3B1478", "#24104F", "#120828", "#FF9A3C", 0.42, "#E0287A", 0.22, 0.022)
    arka("arka-gece", "#0F2456", "#0A1838", "#050B1E", "#8FB8FF", 0.30, "#3A2C8F", 0.25, 0.015)
    isinlar()
    serit("dugme-birincil", "#FFD54A", "#FF8A1F")
    serit("dugme-ikincil", "#8B6BFF", "#5B3BD6")
    serit("dugme-tehlike", "#FF7A7A", "#E0303B")
    serit("dugme-yesil", "#6BE59A", "#1FB45A")
    govde()
    for i in range(6):
        yuz(i)
    for i in range(1, 7):
        zar(i)
    tas()
    kagit()
    makas()
    logo(os.path.join(YAZI, "Baloo2-ExtraBold.ttf"))
    ikonlar()
