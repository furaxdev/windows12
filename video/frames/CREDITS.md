# Crédits — video/frames/

## Provenance

Frames extraites de `Windows_12.1.mp4` (vidéo concept fan-made « Windows 12.1 »
d'AR 4789, YouTube `OZowHEjWn0E` ; copie fournie par FuraxDev le 21/12/2026).
Extraction via `ffmpeg` (21/12/2026) :

- segment d'animation de boot : **t = 120,38 s → 127,53 s** (la vidéo est en
  1920×1080, 60 i/s) ;
- échantillonnage **60 i/s** (toutes les frames) → **430 frames** ;
- **aucun recadrage du logo** : la zone d'animation complète (logo + spinner)
  est conservée, coupée en 176×564 **centrée sur l'écran** (le centre du cadre
  = le centre 960×540 de l'écran d'origine, donc le loader qui centre le bitmap
  replace le logo exactement où la vidéo le place) ;
- fond noir laissé tel quel (l'arrière-plan de la vidéo est noir).

- **`boot/`** (`boot_000.png` … `boot_429.png`, 176×564 RGB) : la séquence
  complète de l'animation de boot — logo Microsoft (fade-in + pop), morphose
  vers le logo « Windows 12 » en dégradé bleu→magenta, apparition puis
  rotation du spinner « C » sous le logo, fondu de sortie. Durée ≈7,17 s à 60 i/s.

## Anciennes frames (supprimées)

Deux extractions précédentes supprimées le 21/12/2026 :
- `logo/` 210×210 + `spinner/` 120×120, échantillonnées à 10 i/s — recadrage trop
  serré (logo coupé pendant la morphose) et durée fausse ;
- `boot/` en 144 frames à 20 i/s — logo complet mais spinner saccadé faute
  d'images intermédiaires.

## Statut légal

Mêmes réserves que `assets/wallpapers/CREDITS.md` et `assets/icons/CREDITS.md` :
contenu tiers (vidéo concept fan-made, pas une création Microsoft ni la nôtre).
Usage strictement personnel (projet non publié) — vérifier/obtenir une
autorisation avant toute publication ou redistribution.

## Usage dans ce projet

Converties en BMP par `builder/tools/gen_boot_animation_frames.py` et utilisées
par `builder/modules/48u-boot-animation-experimental.sh` (animation de boot
HackBGRT, flag `boot_animation_experimental`, voir `assets/boot-animation/README.md`).
