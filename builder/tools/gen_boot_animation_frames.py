#!/usr/bin/env python3
"""gen_boot_animation_frames.py — frames BMP pour HackBGRT animé (animation de boot).

Convertit la séquence `video/frames/boot/boot_XXX.png` (430 frames, 60 i/s, 7,2 s —
l'animation de boot complète telle qu'elle apparaît dans la vidéo concept
« Windows 12.1 », extraite sans recadrage : logo + spinner dans le même cadre)
en `frame_000.bmp` … `frame_429.bmp` (176×564, 24 bits) — format attendu par
HackBGRT (`animation_ext=.bmp`, `animation_prefix=frame_`, `animation_digits=3`).

Le cadrage est centré sur l'écran d'origine (1920×1080) : le bitmap 176×564 est
collé au centre de l'écran par le loader, le logo tombe donc exactement où la
vidéo le place. Fond noir (l'écran de boot est noir, `animation_clear_each_frame=1`).

Durée à 60 i/s : 7,17 s (`animation_max_ms=7167`, `animation_max_preload_mb=256` dans config.txt).

Usage: python3 gen_boot_animation_frames.py [dossier_sortie]
"""
from __future__ import annotations

import sys
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
FRAMES = ROOT / "video" / "frames" / "boot"


def main() -> int:
    out_dir = Path(sys.argv[1]) if len(sys.argv) > 1 else (ROOT / "build" / "_boot_animation")
    out_dir.mkdir(parents=True, exist_ok=True)

    frames = sorted(FRAMES.glob("boot_*.png"))
    if not frames:
        print("frames source absentes (video/frames/boot/boot_*.png)", file=sys.stderr)
        return 1

    for i, path in enumerate(frames):
        Image.open(path).convert("RGB").save(out_dir / f"frame_{i:03d}.bmp", "BMP")

    print(f"{len(frames)} frames -> {out_dir}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
