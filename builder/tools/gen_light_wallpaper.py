#!/usr/bin/env python3
"""gen_light_wallpaper.py — génère assets/wallpapers/generated-lavender-rose.jpg.

Fond d'écran clair du thème « Blossom » (fenêtre Settings / thème clair de la vidéo
concept, frame 456 s) : lavande en haut à gauche → bleu clair en haut à droite →
rose en bas, avec 4 bandes sinusoïdales douces. 100 % procédural (numpy + Pillow),
aucune ressource tierce.

Usage : python3 builder/tools/gen_light_wallpaper.py [fichier_de_sortie]
"""
from __future__ import annotations

import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageFilter

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "assets" / "wallpapers" / "generated-lavender-rose.jpg"

W, H = 1920, 1080


def hexc(s: str) -> np.ndarray:
    s = s.lstrip("#")
    return np.array([int(s[i:i + 2], 16) for i in (0, 2, 4)], dtype=np.float32)


def main() -> int:
    out = Path(sys.argv[1]) if len(sys.argv) > 1 else OUT
    y, x = np.mgrid[0:H, 0:W].astype(np.float32)
    u, v = x / W, y / H

    left, right, bottom = hexc("#C9B6FF"), hexc("#9EC3FF"), hexc("#F59FD4")
    img = left[None, None, :] * (1 - u[..., None]) + right[None, None, :] * u[..., None]
    wv = (v ** 1.25)[..., None]
    img = img * (1 - wv) + bottom[None, None, :] * wv

    # bandes sinusoïdales douces (mêmes teintes que le fond « vagues » du projet)
    bands = [
        (0.42, 0.055, 2.2, 0.4, "#FFFFFF", 0.10),
        (0.58, 0.045, 1.7, 2.1, "#FFFFFF", 0.09),
        (0.72, 0.040, 2.6, 4.3, "#FF9BD2", 0.10),
        (0.84, 0.030, 1.9, 1.1, "#B79CFF", 0.12),
    ]
    for base, amp, freq, phase, col, alpha in bands:
        edge = base + amp * np.sin(2 * np.pi * freq * u + phase)
        band = np.clip((v - edge) / 0.035, 0, 1) * np.clip(1 - (v - edge - 0.22) / 0.05, 0, 1)
        c = hexc(col)
        img = img * (1 - band[..., None] * alpha) + c[None, None, :] * (band[..., None] * alpha)

    im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(0.6))
    out.parent.mkdir(parents=True, exist_ok=True)
    im.save(out, quality=92)
    print("écrit", out, im.size)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
