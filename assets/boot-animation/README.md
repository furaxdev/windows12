# assets/boot-animation — animation de boot « Windows 12 » (HackBGRT animé)

Ce dossier contient **uniquement des composants tiers** (pas de fichier Microsoft) :

| Élément | Origine | Licence |
|---|---|---|
| `hackbgrt/setup.exe`, `efi/*.efi`, `shim-signed/*`, `config.txt`, `splash.bmp` | [stolenm5/Animated-Windows-BootLoader](https://github.com/stolenm5/Animated-Windows-BootLoader) (fork de [Metabolix/HackBGRT](https://github.com/Metabolix/HackBGRT)) — commit `2fb1a3904ae216d7ee19b67d41cf6e491c6c9f6a` (2026-06-01) | MIT (`LICENSE-hackbgrt.txt`) |

**Diff fork vs HackBGRT original** (vérifié par diff des sources) : `src/main.c` +490 lignes
(animation : parsing BMP, préchargement, timing fps), `src/config.c/.h` +92 (11 options
`animation_*`), `src/Setup.cs` +946 (conversion GIF → frames, réglages), `src/EfiBootEntries.cs`
+175. **Aucun appel réseau** dans les sources ni dans `setup.exe` (strings).

Les **frames** (`animation/frame_XXX.bmp`) ne sont **pas** committées en BMP : elles sont converties à
chaque build par `builder/tools/gen_boot_animation_frames.py` depuis `video/frames/boot/`
(430 PNG, 176×564, 60 i/s, 7,2 s — extraction exacte de la vidéo concept, voir
`video/frames/CREDITS.md`) et copiées dans `C:\Windows12\boot-animation\animation\` par
`builder/modules/48u-boot-animation-experimental.sh`.

## Comment ça marche

1. Au premier login, `FirstLogon.ps1` lance
   `C:\Windows12\boot-animation\setup.exe batch install enable-bcdedit`
2. HackBGRT copie son loader dans `\EFI\HackBGRT\` sur l'ESP et crée une entrée de boot
   (`bcdedit`) → au prochain démarrage : `\EFI\HackBGRT\loader.efi` s'exécute avant
   `bootmgfw.efi`.
3. Le loader lit `config.txt` + `animation/frame_*.bmp`, affiche les frames centrées (GOP Blt,
   `animation_fps=60`, `animation_max_ms=7167`, `animation_max_preload_mb=256`), remplace l'image de la **BGRT** (table ACPI) puis
   chaîne vers le vrai `bootmgfw.efi`.

⚠️ **Honnêteté** : le rendu réel au boot est `UNCONFIRMED` (pas de boot Windows dans cet
environnement de dev). À tester dans une VM **UEFI, Secure Boot désactivé** (ou approuver le
*shim* au 1er reboot, voir `hackbgrt/../shim.md` du repo amont), VM jetable.
`setup.exe batch uninstall` retire l'entrée + le dossier.
