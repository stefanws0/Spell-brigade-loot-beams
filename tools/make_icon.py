"""Draw the Thunderstore icon (thunderstore/icon.png, 256x256) in the badge style of the other mods: white ring,
black disc, a white potion bottle with a red beam of light rising out of it. Transparent outside the badge.

Usage: python -I tools/make_icon.py thunderstore/icon.png
"""
import math
import sys

from PIL import Image, ImageDraw, ImageFilter

S = 1024  # drawn large, scaled down at the end for smooth edges
OUT = 256


def main(dst):
    img = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    c = S / 2
    d.ellipse([8, 8, S - 8, S - 8], fill=(20, 20, 20, 255))
    d.ellipse([28, 28, S - 28, S - 28], fill=(245, 245, 245, 255))
    d.ellipse([60, 60, S - 60, S - 60], fill=(8, 8, 8, 255))

    # Beam: soft red glow plus a bright core, fading towards the top.
    beam = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    px = beam.load()
    top, bottom = 90, 620
    for y in range(top, bottom):
        v = (y - top) / (bottom - top)  # 0 at the top, 1 at the bottom
        fade = min(1.0, v ** 0.6 * 1.2)
        for x in range(int(c - 190), int(c + 190)):
            u = abs(x - c) / 190
            core = math.exp(-u * u * 18)
            glow = max(0.0, 1 - u) ** 1.6 * 0.95
            a = min(1.0, core + glow) * fade
            if a <= 0.01:
                continue
            white = core * fade
            r = int(255)
            g = int(60 + 195 * white)
            b = int(75 + 180 * white)
            px[x, y] = (r, g, b, int(255 * a))
    beam = beam.filter(ImageFilter.GaussianBlur(4))
    img.alpha_composite(beam)

    # Potion bottle: round flask, neck and cork, in white.
    d = ImageDraw.Draw(img)
    white = (250, 250, 250, 255)
    d.ellipse([c - 175, 560, c + 175, 900], fill=white)
    d.rectangle([c - 62, 470, c + 62, 620], fill=white)
    d.rounded_rectangle([c - 88, 430, c + 88, 490], radius=18, fill=white)
    # A little liquid line and shine so it reads as a bottle.
    d.chord([c - 140, 600, c + 140, 870], 20, 160, fill=(200, 40, 55, 255))
    d.ellipse([c - 110, 650, c - 60, 720], fill=white)

    # Clip to the badge.
    mask = Image.new("L", (S, S), 0)
    ImageDraw.Draw(mask).ellipse([8, 8, S - 8, S - 8], fill=255)
    img.putalpha(Image.composite(img.getchannel("A"), Image.new("L", (S, S), 0), mask))
    img.resize((OUT, OUT), Image.LANCZOS).save(dst)
    print(f"wrote {dst}")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "thunderstore/icon.png")
