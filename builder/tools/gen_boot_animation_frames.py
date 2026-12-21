#!/usr/bin/env python3
"""gen_boot_animation_frames.py — frames BMP pour HackBGRT animé (animation de boot).

Compose les frames extraites de la vidéo concept (video/frames/) en une séquence
unique pour le loader HackBGRT : logo (transformation Microsoft -> « Windows 12 »
dégradé) en haut, spinner « C » en dessous, sur fond noir (l'écran de boot est
noir ; le loader efface l'écran entre chaque frame).

Source (committée, créditée) : video/frames/logo/logo_XXX.png (210x210 RGBA, 75)
et video/frames/spinner/spinner_XXX.png (120x120 RGBA, 75) — échantillonnage
10 i/s de Windows_12.1.mp4 (voir video/frames/CREDITS.md).

Sortie : frame_000.bmp … frame_074.bmp (400x400, 24 bits) — format attendu par
HackBGRT (`animation_ext=.bmp`, `animation_prefix=frame_`, `animation_digits=3`).
À 20 i/s (config.txt du fork) la séquence de 75 frames dure 3,75 s.

Usage: python3 gen_boot_animation_frames.py [dossier_sortie]
"""
from __future__ import annotations

import sys
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
FRAMES = ROOT / "video" / "frames"

CANVAS = 400
LOGO_POS = (95, 40)     # logo 210x210 centré horizontalement
SPINNER_POS = (140, 260)  # spinner 120x120 centré sous le logo


def main() -> int:
    out_dir = Path(sys.argv[1]) if len(sys.argv) > 1 else (ROOT / "build" / "_boot_animation")
    out_dir.mkdir(parents=True, exist_ok=True)

    logos = sorted((FRAMES / "logo").glob("logo_*.png"))
    spinners = sorted((FRAMES / "spinner").glob("spinner_*.png"))
    if not logos or not spinners:
        print("frames source absentes (video/frames/logo ou spinner)", file=sys.stderr)
        return 1

    n = min(len(logos), len(spinners))
    for i in range(n):
        canvas = Image.new("RGB", (CANVAS, CANVAS), (0, 0, 0))
        logo = Image.open(logos[i]).convert("RGBA")
        spin = Image.open(spinners[i]).convert("RGBA")
        canvas.paste(logo, LOGO_POS, logo)
        canvas.paste(spin, SPINNER_POS, spin)
        canvas.save(out_dir / f"frame_{i:03d}.bmp", "BMP")

    print(f"{n} frames -> {out_dir}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
