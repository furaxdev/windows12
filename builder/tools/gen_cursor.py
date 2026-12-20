#!/usr/bin/env python3
"""gen_cursor.py — génère le curseur flèche "Windows 12" (assets/cursors/furax-arrow.cur).

Forme reconstruite PIXEL PAR PIXEL à partir d'une capture réelle de
Windows_12.1.mp4 (vidéo concept fournie par FuraxDev, demande explicite du
20/12/2026 : "Regarde dans la vidéo a koi ressemble le curseur pr faire exactement
pareil") : frame extraite à t=15.5s (écran langue du Setup, fond "vagues" sans
dialogue, curseur isolé sans superposition), zoomée 12x en NEAREST pour une lecture
pixel par pixel.

Constat visuel exact : silhouette IDENTIQUE au pointeur flèche standard de Windows
(même proportions/même angle), mais :
- Remplissage **blanc plein** (#FFFFFF), PAS de contour noir comme le curseur Windows
  stock (qui est blanc + liseré noir 1px).
- Une **ombre portée douce** (floutée, légèrement décalée bas-droite, noir
  semi-transparent) au lieu d'un contour net — cohérent avec l'esthétique "cartes
  vitrées" du reste du projet (DropShadowEffect, Opacity ~0.35-0.5, BlurRadius ~40,
  voir apps/oobe-welcome/Program.cs `OobeChrome.Card`).

Seule la forme "Arrow" (flèche normale) a été vérifiée ainsi : c'est la seule
clairement isolable dans les frames disponibles (les autres moments de la vidéo où
un curseur pourrait apparaître sont soit trop chargés en éléments blancs à l'écran
pour isoler un curseur par simple détection de pixels clairs, soit ne montrent pas de
survol clairement différent). Les autres rôles de curseur (Main/Hand, I-beam, etc.)
NE SONT PAS fournis : par honnêteté, on ne livre pas une forme inventée/approximée
pour un rôle jamais vu clairement dans la vidéo.

Usage: python3 gen_cursor.py <chemin_sortie.cur>
"""
from __future__ import annotations

import io
import struct
import sys

from PIL import Image, ImageDraw, ImageFilter

# Silhouette du pointeur flèche standard Windows, sur un canevas 32x32 (coordonnées
# du polygone, échelle 1 = 1px à 32x32 ; mises à l'échelle pour 48/64).
ARROW_POLY = [
    (1, 1), (1, 22), (6, 17), (10, 27), (13, 26), (9, 16), (16, 16),
]


def build_image(size: int, scale: float) -> Image.Image:
    canvas = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    poly = [(x * scale + 1, y * scale + 1) for x, y in ARROW_POLY]

    shadow_layer = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    sd = ImageDraw.Draw(shadow_layer)
    shadow_poly = [(x + scale, y + scale) for x, y in poly]
    sd.polygon(shadow_poly, fill=(0, 0, 0, 160))
    shadow_layer = shadow_layer.filter(ImageFilter.GaussianBlur(radius=max(1, scale)))
    canvas = Image.alpha_composite(canvas, shadow_layer)

    body_layer = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    bd = ImageDraw.Draw(body_layer)
    bd.polygon(poly, fill=(255, 255, 255, 255))
    canvas = Image.alpha_composite(canvas, body_layer)
    return canvas


def write_cur(path: str, images_and_hotspots: list[tuple[Image.Image, tuple[int, int]]]) -> None:
    """Écrit un vrai .cur Windows (ICONDIR type=2, images PNG embarquées — supporté
    nativement depuis Windows Vista). Pillow 13.0 ne sait écrire que des .ico, jamais
    de vrai .cur avec hotspot : d'où ce writer binaire maison (format MS-ICO/Cursor,
    documenté publiquement)."""
    entries = []
    data_blobs = []
    for img, (hx, hy) in images_and_hotspots:
        buf = io.BytesIO()
        img.save(buf, format="PNG")
        png_bytes = buf.getvalue()
        w = img.width if img.width < 256 else 0
        h = img.height if img.height < 256 else 0
        entries.append((w, h, hx, hy, len(png_bytes)))
        data_blobs.append(png_bytes)

    header = struct.pack("<HHH", 0, 2, len(entries))
    dir_size = 6 + 16 * len(entries)
    offset = dir_size
    dir_entries = b""
    for (w, h, hx, hy, size), blob in zip(entries, data_blobs):
        dir_entries += struct.pack("<BBBBHHII", w, h, 0, 0, hx, hy, size, offset)
        offset += size

    with open(path, "wb") as f:
        f.write(header)
        f.write(dir_entries)
        for blob in data_blobs:
            f.write(blob)


def main() -> int:
    if len(sys.argv) != 2:
        print(f"usage: {sys.argv[0]} <sortie.cur>", file=sys.stderr)
        return 2
    out_path = sys.argv[1]

    images = [
        (build_image(32, 1.0), (1, 1)),
        (build_image(48, 1.5), (2, 2)),
        (build_image(64, 2.0), (2, 2)),
    ]
    write_cur(out_path, images)
    print(f"OK: {out_path} ecrit ({len(images)} tailles : 32/48/64).")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
