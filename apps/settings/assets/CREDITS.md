# apps/settings/assets — crops pixel par pixel de la vidéo concept

Icônes et images **extraites directement de la vidéo** « Windows 12.1 » (AR 4789,
youtu.be/OZowHEjWn0E) sur les frames où la fenêtre Paramètres est affichée :

| Fichier | Frame | Contenu |
|---|---|---|
| `nav_*.png` | 456 s (thème clair) | les 11 icônes de la barre latérale, 28×28 |
| `nd_*.png` | 444 s (thème sombre) | les mêmes icônes en thème sombre |
| `row_background.png`, `row_colors.png`, `row_themes.png`, `row_lockscreen.png` | 456 s | icônes des lignes de la page Personalization (30×28) |
| `srow_1..5.png` | 444 s | icônes des lignes System (Display, Sound, Notifications, Focus assist, Power & battery) |
| `theme_1..6.png` | 456 s | les 6 vignettes de thèmes (128×72) |
| `preview_light.png` | 456 s | l'aperçu du bureau (324×181) |
| `hero_system_dark.png` | 444 s | le bloc appareil de la page System (820×120) |
| `avatar.png`, `search.png`, `dsearch.png`, `burger.png`, `gear.png`, `tab_gear.png`, `tab_plus.png`, `tab_close.png`, `dtab_close.png`, `win_min.png`, `win_max.png`, `win_close.png`, `chevron.png`, `dchevron.png` | 456 s / 444 s | chrome de la fenêtre (boutons, onglet, chevrons) |

`chevron.png` / `dchevron.png` sont détourés (alpha calculé par distance au fond) pour se poser
sur n'importe quelle carte.

Coordonnées, tailles et couleurs relevées sur les frames 444 s et 456 s (fenêtre 1188×776 px à
l'écran 1920×1080) sont dans `../Chrome.cs` (constantes et commentaires).

Contenu tiers (vidéo concept fan-made, pas une création Microsoft) — usage strictement personnel,
même réserve que `assets/wallpapers/CREDITS.md` et `video/frames/CREDITS.md`.
