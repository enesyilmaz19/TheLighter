# Arayüz görsellerinin kaynağı

Unity bu klasörü görmez (adı `~` ile bitiyor); oyuna girmez, sadece görselleri yeniden üretmek için.

```
pip install cairocffi cairosvg fonttools pillow
python3 uret.py                      # görseller: ../Resources/TheLighter/Gorsel/*.png
python3 uret.py Baloo2[wght].ttf     # fontlar da: ../Resources/TheLighter/Yazi/*.ttf
```

Değişken font: https://github.com/google/fonts/tree/main/ofl/baloo2 (OFL). İkonlar `ikon/` altında
(Material Symbols Rounded, Apache 2.0). Yeni ikon için `uret.py` içindeki `IKONLAR` listesine ekle.

Uygulamanın adı değişirse logo `logo()` içinde yeniden üretilir (i'nin noktası alev).
