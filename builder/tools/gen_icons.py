#!/usr/bin/env python3
"""gen_icons.py — génère les 5 icônes système "Windows 12" (assets/icons/*.ico), 100%
originales (formes géométriques simples en dégradé Pillow, aucune ressource tierce),
mêmes couleurs que partout ailleurs dans le projet (apps/oobe-welcome/Screens/
Personalize.cs : Violet #A78BFA, Magenta #F472B6, Bleu nuit #3B4EE0, Turquoise #2DD4BF).

Usage: python3 gen_icons.py [dossier_sortie]
"""
from __future__ import annotations

import sys

from PIL import Image, ImageDraw

VIOLET = (0xA7, 0x8B, 0xFA)
MAGENTA = (0xF4, 0x72, 0xB6)
BLEU_NUIT = (0x3B, 0x4E, 0xE0)
TURQUOISE = (0x2D, 0xD4, 0xBF)
S = 256


def gradient_bg(c1, c2):
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    px = im.load()
    for y in range(S):
        t = y / (S - 1)
        r = int(c1[0] * (1 - t) + c2[0] * t)
        g = int(c1[1] * (1 - t) + c2[1] * t)
        b = int(c1[2] * (1 - t) + c2[2] * t)
        for x in range(S):
            px[x, y] = (r, g, b, 255)
    return im


def rounded_mask(radius):
    mask = Image.new("L", (S, S), 0)
    d = ImageDraw.Draw(mask)
    d.rounded_rectangle((0, 0, S - 1, S - 1), radius=radius, fill=255)
    return mask


def build(draw_fn, name, c1, c2, out_dir):
    bg = gradient_bg(c1, c2)
    bg.putalpha(rounded_mask(S // 6))
    d = ImageDraw.Draw(bg)
    draw_fn(d)
    bg.save(f"{out_dir}/{name}.ico", sizes=[(16, 16), (32, 32), (48, 48), (256, 256)])
    print("saved", name)


def recycle_empty(d):
    w = S * 0.5
    d.rectangle((S * 0.28, S * 0.35, S * 0.28 + w, S * 0.8), outline=(255, 255, 255, 235), width=S // 20)


def recycle_full(d):
    w = S * 0.5
    d.rectangle((S * 0.28, S * 0.35, S * 0.28 + w, S * 0.8), fill=(255, 255, 255, 235))


def this_pc(d):
    d.rounded_rectangle((S * 0.2, S * 0.25, S * 0.8, S * 0.65), radius=S * 0.05, outline=(255, 255, 255, 235), width=S // 18)
    d.rectangle((S * 0.35, S * 0.68, S * 0.65, S * 0.75), fill=(255, 255, 255, 235))


def user_files(d):
    d.ellipse((S * 0.35, S * 0.2, S * 0.65, S * 0.5), fill=(255, 255, 255, 235))
    d.pieslice((S * 0.2, S * 0.45, S * 0.8, S * 0.95), 180, 360, fill=(255, 255, 255, 235))


def network(d):
    d.ellipse((S * 0.4, S * 0.2, S * 0.6, S * 0.4), fill=(255, 255, 255, 235))
    d.ellipse((S * 0.15, S * 0.6, S * 0.35, S * 0.8), fill=(255, 255, 255, 235))
    d.ellipse((S * 0.65, S * 0.6, S * 0.85, S * 0.8), fill=(255, 255, 255, 235))
    d.line((S * 0.5, S * 0.4, S * 0.25, S * 0.6), fill=(255, 255, 255, 235), width=S // 25)
    d.line((S * 0.5, S * 0.4, S * 0.75, S * 0.6), fill=(255, 255, 255, 235), width=S // 25)


def main() -> int:
    out_dir = sys.argv[1] if len(sys.argv) > 1 else "."
    build(recycle_empty, "recycle-bin-empty", BLEU_NUIT, VIOLET, out_dir)
    build(recycle_full, "recycle-bin-full", MAGENTA, VIOLET, out_dir)
    build(this_pc, "this-pc", BLEU_NUIT, TURQUOISE, out_dir)
    build(user_files, "user-files", VIOLET, MAGENTA, out_dir)
    build(network, "network", TURQUOISE, BLEU_NUIT, out_dir)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
