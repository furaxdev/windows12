# Crédits — video/frames/

## Provenance

Frames extraites par FuraxDev + Claude (21/12/2026) depuis `Windows_12.1.mp4`,
la vidéo concept fan-made "Windows 12.1" fournie par FuraxDev pour ce projet
(voir `docs/VIDEO_ANALYSIS.md`). Extraction via `ffmpeg` (échantillonnage
10 images/seconde entre t=0 et t=7.5s), recadrage fixe + masque alpha par seuil
de luminosité (zones quasi-noires de l'arrière-plan rendues transparentes).

- **`logo/`** (75 frames, `logo_000.png` à `logo_074.png`) : la transformation
  du logo Microsoft (rouge/vert/bleu/jaune) vers le logo "Windows 12" en
  dégradé bleu→magenta, telle qu'elle apparaît dans l'ouverture de la vidéo.
- **`spinner/`** (75 frames, `spinner_000.png` à `spinner_074.png`) : l'anneau
  de chargement ("C" qui tourne) affiché sous le logo pendant la même séquence.

## Statut légal

Mêmes réserves que `assets/wallpapers/CREDITS.md` et `assets/icons/CREDITS.md` :
contenu tiers (vidéo concept fan-made, pas une création Microsoft ni la nôtre).
Usage strictement personnel (projet non publié) — vérifier/obtenir une
autorisation avant toute publication ou redistribution.

## Usage dans ce projet

Ce sont de simples images statiques (pas de code, pas de mécanisme
d'installation). Elles ne sont reliées à aucun module du builder pour
l'instant — disponibles comme matériau de référence/source pour un futur
usage (par exemple un écran animé affiché à l'ouverture de session, voir
discussion du 21/12/2026 sur les limites de ce qui peut toucher au boot
UEFI lui-même, documentées dans `docs/FEATURES.md`).
