# FEATURES.md — Inventaire des fonctionnalités

Basé sur `docs/VIDEO_ANALYSIS.md`. États possibles : `PLANNED` (pas commencé), `PROTOTYPE` (ébauche non fiable), `PARTIAL` (fonctionne partiellement), `IMPLEMENTED` (fonctionne), `TESTED` (fonctionne + vérifié en VM Windows), `CONCEPT ONLY` (non réalisable proprement — alternative documentée), `IMPLEMENTABLE` (déjà natif à Windows 11, réglage/registre suffisant, non encore branché au builder).

**Au 05/09/2026 : le pipeline de build (Phase 2) est validé de bout en bout contre une vraie ISO Windows 11 25H2 officielle.** Fond d'écran, thème sombre/accent, branding "By FuraxDev" (winver) sont `IMPLEMENTED` — mécanismes confirmés par extraction/lecture directe du WIM généré. **Le boot réel en VM/matériel reste non confirmé** (limite de cet environnement de développement, voir `docs/TROUBLESHOOTING.md`) — c'est la prochaine validation à faire. Tout le reste du tableau ci-dessous reste `PLANNED` tant que non implémenté.

**Mise à jour du 12/12/2026** : le mécanisme de rollback en un clic (ex-module `49-rollback-scripts.sh` + `scripts/rollback/`) a été retiré du projet (demande explicite de FuraxDev). La restauration système native de Windows (point de restauration créé au premier login, voir backlog #79) reste le seul filet de sécurité.

---

## 🖥️ Desktop

| Fonctionnalité | État | Faisabilité | Implémentation envisagée |
|---|---|---|---|
| Fond d'écran par défaut du bureau (image statique façon "vagues" bleu/magenta) | `IMPLEMENTED` | Facile | `builder/modules/45-wallpaper.sh` : remplace `Windows/Web/Wallpaper/Windows/img0.jpg` (fond par défaut, chemin confirmé sur une vraie ISO Win11 25H2) par `assets/wallpapers/furax-wave-primary.jpg` (redimensionné en cover-fit), + configure `HKCU\Control Panel\Desktop` du profil `Default` (WallPaper/WallpaperStyle=10/TileWallpaper=0) pour que les nouveaux comptes l'utilisent en mode Remplir. Vérifié : fichier remplacé et clés registre confirmées présentes dans le WIM généré (extraction directe). **Non encore vérifié : rendu réel au premier login dans une VM** (`TESTED` réservé à ça). |
| Fond d'écran "vagues" **animé** (vidéo/parallaxe en fond de bureau) | `PLANNED` | Difficile | Nécessiterait un wallpaper engine tiers (ex. Lively Wallpaper) — pas dans ce projet à ce stade |
| Logo "Win12" géant flottant sur le bureau | `PARTIAL` | Facile | Le fond d'écran `furax-wave-primary.jpg` intègre déjà un petit logo (fait par l'artiste d'origine, voir `assets/wallpapers/CREDITS.md`), visible en bas à gauche. Un logo Windows 12 séparé et attribué a été ajouté (`assets/icons/windows12-logo-fanmade.png`, voir `assets/icons/CREDITS.md`) mais **n'est volontairement PAS superposé au wallpaper actuel** : un essai de superposition (`builder/tools/prepare_wallpaper.py`, fonction `overlay_logo`) a produit un doublon visuel disgracieux avec le logo déjà présent dans l'image — constaté visuellement, retiré. L'asset reste disponible pour un usage futur distinct (autre fond d'écran sans logo intégré, icône, écran de démarrage). |
| Thème par défaut sombre + accent coloré (dérivé du fond d'écran) | `IMPLEMENTED` | Facile | `builder/modules/46-theme.sh` : `AppsUseLightTheme`/`SystemUsesLightTheme`=0, `EnableTransparency`=1, `ColorPrevalence`=1, `AutoColorization`=1 (profil `Default`). Vérifié par lecture directe de `NTUSER.DAT` dans le WIM généré. **Non encore vérifié visuellement en VM.** Ne reproduit PAS un dégradé magenta/bleu réel sur les surfaces (Windows n'a qu'une seule couleur d'accent unie, pas de dégradé natif) — l'accent est une couleur unie extraite automatiquement du fond d'écran. |
| Gestion des fenêtres (Snap, coins arrondis, ombres) | `IMPLEMENTABLE` | Facile | Déjà natif à Windows 11 (Snap Layouts, coins arrondis DWM) — juste s'assurer que les réglages par défaut du profil `full.yaml` les activent |
| Widgets desktop persistants (météo mini-widget visible même hors du panneau Widgets) | `PLANNED` | Moyenne | App tierce légère (`apps/`) ou intégration Rainmeter/Lively, documentée comme dépendance tierce optionnelle |
| Interactions bureau (clic droit, icônes) | `IMPLEMENTABLE` | Facile | Stock Windows 11, non modifié |

## 🪟 Fenêtres

| Fonctionnalité | État | Faisabilité | Implémentation envisagée |
|---|---|---|---|
| Coins arrondis | `IMPLEMENTABLE` | Facile | Natif Win11 (DWM), déjà actif par défaut |
| Ombres | `IMPLEMENTABLE` | Facile | Natif Win11 |
| Transparence / matériau (Acrylic/Mica) | `IMPLEMENTABLE` | Facile | Natif Win11, réglage `Personnalisation > Couleurs > Effets de transparence` |
| Animations d'ouverture/fermeture | `IMPLEMENTABLE` | Facile | Natif Win11 |
| Snapping | `IMPLEMENTABLE` | Facile | Natif Win11 (Snap Layouts déjà avancé, pas besoin de recréer) |
| Transitions au redimensionnement | `IMPLEMENTABLE` | Facile | Natif Win11 |
| Style visuel des cartes vitrées "concept" (au-delà du Mica natif) | `CONCEPT ONLY` (pour les fenêtres système) | Difficile | Réservé aux apps tierces qu'on développe (`apps/`), pas aux fenêtres Explorer/Paramètres natives |

## 🟦 Barre des tâches

| Fonctionnalité | État | Faisabilité | Implémentation envisagée |
|---|---|---|---|
| Position (bas, centrée) | `IMPLEMENTED` | Facile | `builder/modules/46-theme.sh` : `TaskbarAl`=1 (icônes centrées, déjà le défaut Win11, réglé explicitement dans le profil `Default`) |
| Couleur d'accent visible sur la barre (fond sombre + teinte dérivée du wallpaper) | `IMPLEMENTED` | Facile | `builder/modules/46-theme.sh` : `ColorPrevalence`=1 + `AutoColorization`=1. Vérifié par lecture registre ; rendu visuel réel **non encore vérifié en VM**. |
| Barre flottante en pilule avec marges (coins très arrondis, détachée des bords) | `PARTIAL` (compilation+dépôt `TESTED`, rendu visuel `UNCONFIRMED`) | Moyenne/Difficile | **Pivot du 26/09/2026** (demande explicite de l'utilisateur : "pas de Windhawk ou truc tiers, on dev notre propre barre") — abandon du plan Windhawk, remplacé par `apps/taskbar/` : vraie application C#/.NET 8 WPF, code 100% du projet, masque la vraie barre Windows (`Shell_TrayWnd` + `ShowWindow`, API Win32 publique) et affiche 3 pilules flottantes maison par-dessus, restaurée automatiquement à la fermeture (y compris crash/fin de tâche forcée). Compilée à la volée au build (`dotnet publish -r win-x64 --self-contained`) par `builder/modules/48-taskbar-experimental.sh`, jamais committée en binaire. Flag de profil `taskbar_floating_pill_experimental` toujours désactivé par défaut. **Vérifié réellement** : la compilation produit un vrai exécutable Windows PE32+ (confirmé via `file`), et son dépôt + la clé de démarrage auto (`Run`) dans l'ISO générée sont confirmés par extraction directe du WIM. **Zone système complète (icônes tierces, flyouts) volontairement PAS réimplémentée** — sous-système reconnu comme l'un des plus complexes de tout remplacement de shell Windows, hors périmètre du MVP (icônes statiques + Win+A vers les vrais Paramètres rapides à la place). **Style ajusté le 18/10/2026** (demande explicite : "style flottant comme KDE Plasma") — coins quasi-capsule (rayon 22, contre 16 avant), fond plus aéré (moins opaque), ombre plus diffuse/douce. La disposition des 3 îles (positions/marges) reste inchangée, dérivée de la vraie frame vidéo — seul l'habillage visuel (`Controls.PillChrome`) a changé. Rendu visuel réel `UNCONFIRMED` (pas de boot Windows possible dans l'environnement de dev). Voir `ui/taskbar/EXPERIMENTAL-floating-pill/README.md` pour le détail complet, y compris l'historique de la décision. |
| Widget météo intégré dans la barre | `PARTIAL` | Moyenne | `apps/taskbar/Pills/WeatherPill.cs` — pilule dédiée, mêmes valeurs que la vraie frame vidéo ("28° Sunny, H:34°/L:23°"), mais **données STATIQUES** pour ce MVP (pas d'appel API météo réel — demanderait de gérer une clé API, hors périmètre de ce premier jet). Compilation + dépôt vérifiés, rendu visuel `UNCONFIRMED` — même statut que la barre flottante elle-même (#6, voir plus haut). |
| Pilule "en cours de lecture" (musique) dans la barre | `PARTIAL` (22/12/2026) | Facile/Moyenne | Demande explicite de FuraxDev ("ya le truc de musique dans la taskbar ??") — absente de la vidéo elle-même (qui ne montre que "Media Player" comme service activable dans le panneau Widgets natif, pas un contrôle intégré à la barre), ajoutée comme amélioration propre au projet. `apps/taskbar/Pills/MediaPill.cs` : contrairement à la météo, **données RÉELLES** — lit la vraie session média active via l'API native `Windows.Media.Control.GlobalSystemMediaTransportControlsSessionManager` (System Media Transport Controls, dispo depuis Windows 10 1809), titre/artiste + boutons Précédent/Lecture-Pause/Suivant agissant sur la vraie lecture en cours (Spotify, navigateur, etc.), pas une réimplémentation. **Visible uniquement quand une lecture est active** (masquée sinon, pas de pilule vide permanente) ; apparaît à l'opposé de la météo dans le groupe de pilules (météo à gauche → musique après la pilule Système, à droite). Nécessite `net8.0-windows10.0.19041.0` (TFM relevé depuis `net8.0-windows`, seule app du projet à utiliser des API WinRT) — **vérifié réellement** : l'API SMTC compile et résout sans erreur, `dotnet publish` produit un vrai PE32+ (`file` confirmé), module `48-taskbar-experimental.sh` mis à jour et retesté en isolation avec le nouveau chemin de publication. Rendu réel (détection effective d'une lecture en cours sur un vrai Windows) `UNCONFIRMED`. |
| Icônes (style, espacement) | `PARTIAL` | Facile (via thème d'icônes) | Pack d'icônes custom dans `assets/icons/` |
| Animations | `PARTIAL` | Facile | Natif Win11 en grande partie |
| Zone système (horloge, réseau, volume) | `IMPLEMENTABLE` | Facile | Natif Win11 |
| Interactions (survol, clic) | `IMPLEMENTABLE` | Facile | Natif Win11 |

## 🏠 Menu Démarrer

| Fonctionnalité | État | Faisabilité | Implémentation envisagée |
|---|---|---|---|
| Layout épinglé (grille d'apps) | `IMPLEMENTABLE` | Facile | Déjà natif à Win11 |
| Recherche intégrée | `IMPLEMENTABLE` | Facile | Déjà natif à Win11 |
| Salutation dynamique "Good Afternoon, [Nom]!" | `CONCEPT ONLY` (Start réel) / `PLANNED` (app tierce) | Difficile | App de remplacement tierce (`apps/start/`), jamais un patch du vrai `StartMenuExperienceHost` |
| Mini-carte horloge/calendrier dans le Démarrer | `PLANNED` | Difficile | App tierce |
| Rail alphabétique A-Z inline (fusion pinned + all apps) | `PLANNED` | Difficile | App tierce |
| Section "Your last activities" | `PARTIAL` | Facile (le natif a déjà "Recommended") | Réutilise le natif, renommage visuel seulement possible via app tierce |
| Animations d'ouverture | `IMPLEMENTABLE` | Facile | Natif Win11 |
| Design (cartes vitrées, dégradés) | `PLANNED` (natif limité) | Difficile | Réservé à l'app tierce ; le vrai Start ne peut pas être re-thémé aussi profondément |

## 📁 Explorateur

| Fonctionnalité | État | Faisabilité | Implémentation envisagée |
|---|---|---|---|
| Interface générale (dark mode, espacement) | `IMPLEMENTABLE` | Facile | Thème sombre natif + réglages |
| Onglets façon navigateur | `IMPLEMENTABLE` | Facile | Déjà natif à Win11 (22H2+) |
| Navigation (breadcrumb, historique) | `IMPLEMENTABLE` | Facile | Natif |
| Panneau latéral | `IMPLEMENTABLE` | Facile | Natif |
| Fonction "Tags" à puces de couleur | `CONCEPT ONLY` (intégration native) / `PLANNED` (app séparée) | Difficile | App/extension tierce de gestion de tags (métadonnées NTFS), pas d'injection dans le vrai panneau de navigation |
| Icônes | `PARTIAL` | Facile | Pack d'icônes custom |
| Animations | `IMPLEMENTABLE` | Facile | Natif |
| Menus contextuels | `IMPLEMENTABLE` | Facile | Natif, extensible via shell extensions si besoin |
| Position des toasts de notification (haut-droite vs bas-droite natif) | `CONCEPT ONLY` | Difficile | Non configurable proprement, non modifié |

## 🔔 Notifications / Quick Settings

| Fonctionnalité | État | Faisabilité | Implémentation envisagée |
|---|---|---|---|
| Centre de notifications (contenu, "Clear all") | `IMPLEMENTABLE` | Facile | Natif Win11 |
| Texte d'état vide personnalisé ("No more notifications") | `CONCEPT ONLY` | Difficile | Texte système, non éditable proprement |
| Réglages rapides (tuiles, sliders) — contenu | `IMPLEMENTABLE` | Facile | Natif Win11 |
| Style visuel (dégradés, coins) des Quick Settings | `CONCEPT ONLY` / `PLANNED` si patch shell | Difficile | Dépend du même patch shell que la barre des tâches |
| Widgets (météo, calendrier, tâches, notes) | `PARTIAL` | Facile (le natif existe) | Panneau Widgets natif de Win11 déjà très proche en fonction |
| Widget "News" avec sources | `PARTIAL` | Facile | Natif (piloté par Microsoft, contenu non personnalisable côté client) |
| "Widget settings" (interrupteurs par service) | `IMPLEMENTABLE` | Facile | Natif |
| Interactions/animations | `IMPLEMENTABLE` | Facile | Natif |

## ⚙️ Paramètres

| Fonctionnalité | État | Faisabilité | Implémentation envisagée |
|---|---|---|---|
| Interface / navigation générale | `IMPLEMENTABLE` | Facile | Structure déjà très proche du natif Win11, pas de reconstruction nécessaire |
| Pages Système / Personnalisation / Comptes etc. | `IMPLEMENTABLE` | Facile | Natif |
| Transition de thème "live" en plein écran (fondu coloré) | `PLANNED` | Moyenne | Overlay tiers déclenché sur changement de wallpaper/thème (watcher registre) |
| Sélecteur de thème (galerie de vignettes) | `IMPLEMENTABLE` | Facile | Natif, packs `.theme` custom dans `assets/themes/` |
| Composants (sliders, toggles) | `IMPLEMENTABLE` | Facile | Natif |
| Animations | `IMPLEMENTABLE` | Facile | Natif |

## 🔐 Écran de connexion

| Fonctionnalité | État | Faisabilité | Implémentation envisagée |
|---|---|---|---|
| Lock Screen — fond d'écran | `IMPLEMENTABLE` | Facile | Registre `PersonalizationCSP` / fichier de fond custom |
| Lock Screen — diaporama (plusieurs fonds) | `PARTIAL` (natif = auto, pas swipe) | Facile | Diaporama natif Win11 avec pack `assets/wallpapers/` |
| Lock Screen — swipe manuel + indice tactile | `CONCEPT ONLY` | Difficile | `LockApp.exe` fermé, non modifiable proprement |
| Login — salutation dynamique | `CONCEPT ONLY` | Difficile | `LogonUI` fermé, non modifiable proprement |
| Login — informations système affichées | `IMPLEMENTABLE` | Facile | Comportement déjà natif (nom de compte) |
| Animations (déverrouillage, transition blur) | `IMPLEMENTABLE` | Facile | Natif Win11 (effet Acrylic déjà présent) |

## 🏷️ Branding "By FuraxDev"

| Fonctionnalité | État | Faisabilité | Implémentation envisagée |
|---|---|---|---|
| "By FuraxDev" dans la boîte de dialogue "About Windows" (winver) | `IMPLEMENTED` | Facile | `builder/modules/42-branding.sh` : `RegisteredOwner`="User" / `RegisteredOrganization`="By FuraxDev" (`HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion`) — mécanisme standard Windows (licence affichée dans winver), pas un patch. Vérifié par lecture directe de la ruche SOFTWARE dans le WIM généré. **Rendu visuel réel dans winver non encore vérifié en VM.** |
| Informations OEM (fabricant/modèle) dans Paramètres | `PARTIAL` — à lire précisément, voir détail | Facile (écriture) / **incertaine (affichage)** | Deux choses bien distinctes à ne pas confondre : **(1) l'écriture registre** — `builder/modules/42-branding.sh` écrit `HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\OEMInformation` (Manufacturer/Model/SupportURL) — **ça, c'est `IMPLEMENTED` et vérifié** : la clé et les valeurs ont été relues avec succès via `hivexget` directement dans le WIM généré, donc l'écriture fonctionne réellement. **(2) l'affichage dans l'interface Windows** — ça reste `UNCONFIRMED`, et honnêtement plus proche d'un doute que d'un "PARTIAL" optimiste : `OEMInformation` est historiquement un mécanisme de branding **Windows 7/8/10** (visible dans l'ancien Panneau de configuration → Système, onglet général, logo/fabricant). Le nouveau design "Paramètres → Système → À propos" de Windows 11 **n'a, à notre connaissance, pas de champ confirmé qui lise cette clé** — il se peut donc que ces informations ne s'affichent nulle part de visible dans l'UI moderne de Windows 11, même si la clé existe bel et bien en registre. **Ne pas présenter ce point comme "de la marque visible dans les Paramètres" tant qu'un test réel sur un Windows 11 démarré n'a pas confirmé où (ou si) ça s'affiche.** Le point fiable et démontrable pour la marque "By FuraxDev" reste `RegisteredOrganization` (winver), voir la ligne au-dessus. |
| Numéro de build / nom de produit Windows modifié en "Windows 12.1" | `PARTIAL` (expérimental) | Très difficile | Labo expérimental "aggressive" tenté et vérifié le 01/10/2026 (demande explicite de FuraxDev, risques acceptés) — voir `docs/AGGRESSIVE_DEBRANDING_LAB.md`. 1 343 fichiers non-registre contenant "Windows 11" (PE, .mui, texte, ressources) patchés en "Windows 12" à longueur égale, vérifié par un second scan indépendant (0 occurrence restante hors registre). Source réelle du texte affiché identifiée : `Windows/Branding/Basebrd/basebrd.dll`, pas le registre (qui contient déjà "Windows 10" par un bug connu de Microsoft, sans effet sur l'affichage réel). 20 fichiers signés voient leur signature Authenticode invalidée (assumé). Registre CBS/Windows Update (identifiants de paquets) et chaîne de boot volontairement intacts. **Rendu réel au boot non testé** (pas de boot possible dans cet environnement). |

## 🎨 Design System

Voir `docs/DESIGN_SYSTEM.md` pour le détail complet. Résumé de faisabilité :

| Aspect | État | Faisabilité |
|---|---|---|
| Couleurs (dégradé magenta↔bleu, palette) | `PLANNED` | Facile (accent color + assets) |
| Typographie | `IMPLEMENTABLE` | Facile (police système déjà proche ; personnalisation limitée sans casser la lisibilité système) |
| Tailles / espacements | `PARTIAL` | Moyenne (limité aux apps tierces) |
| Rayons (coins arrondis) | `IMPLEMENTABLE` | Facile (déjà natif) |
| Ombres | `IMPLEMENTABLE` | Facile (déjà natif) |
| Transparence / matériaux | `IMPLEMENTABLE` | Facile (déjà natif) |
| Icônes | `PLANNED` | Facile à Moyenne (pack d'icônes complet = travail de design) |
| Animations / transitions custom | `PARTIAL` | Difficile au-delà du natif |

---

## Synthèse : où l'effort de développement doit porter en priorité

1. **Facile, natif, haute valeur perçue** (Phase 2-3) : thème par défaut, wallpapers, accent color, alignement barre des tâches, coins/ombres/transparence (déjà actifs), icônes custom, sons.
2. **Moyenne difficulté, fort impact visuel** (Phase 4-5) : re-thème de la barre des tâches (patch shell tiers à évaluer sérieusement — c'est l'élément qui rapproche le plus visuellement du concept), diaporama de verrouillage, overlay de transition de thème.
3. **Difficile, nécessite des apps tierces dédiées** (Phase 5+) : Menu Démarrer personnalisé, widget board maison, Explorateur "Tags".
4. **`CONCEPT ONLY`, ne pas tenter** : LogonUI, LockApp, StartMenuExperienceHost en profondeur, position des toasts, build number falsifié. *(Mise à jour 12/09/2026 : le fond d'écran de l'assistant Setup/boot USB, lui, s'est révélé faisable et est maintenant `IMPLEMENTED` — voir `builder/modules/44-installer-background.sh` ci-dessous. Ne pas généraliser trop vite le "CONCEPT ONLY" avant d'avoir vraiment inspecté le WIM concerné.)*

## 💿 Installateur Windows Setup (boot USB)

| Fonctionnalité | État | Faisabilité | Implémentation envisagée |
|---|---|---|---|
| Fond d'écran de l'assistant Setup (écran bleu au boot USB) | `IMPLEMENTED` | Facile (une fois localisé) | `builder/modules/44-installer-background.sh` : monte `boot.wim` (index 2 "Microsoft Windows Setup", séparé d'`install.wim`), remplace `sources/background.bmp` ET `Windows/System32/setup.bmp` — malgré l'extension `.bmp` ce sont en réalité des PNG RGBA (confirmé via `file`), 1024×768 sur l'ISO 25H2 testée. Build réel exécuté avec succès (06/09/2026), fichiers confirmés remplacés après commit/démontage. **Mise à jour du 26/09/2026** (demande utilisateur — habillage visuel du Setup) : overlay texte "Windows 12" (DejaVu Sans Bold, cuit dans le PNG) + recadrage de la source (`--crop-right-frac 0.32`) pour exclure un élément graphique déjà intégré par l'artiste dans `furax-wave-primary.jpg` qui se chevauchait visuellement. **Vérifié en extrayant directement le fichier réel de `boot.wim` généré et en l'inspectant visuellement (pas une supposition)** — voir aussi la ligne "Logo/watermark" ci-dessous pour pourquoi le logo lui-même n'est PAS superposé. **Rendu au boot réel Windows Setup non vérifiable dans cet environnement** (`TESTED` réservé à ça), mais le contenu exact du fichier qui serait affiché est, lui, confirmé. |
| Mise en page / style des boutons et texte de l'assistant | `CONCEPT ONLY` | Très difficile | Compilé en ressources PE dans `SetupPlatform.exe`/`SetupHost.exe` — pas de fichier séparé équivalent au background, patch de ressources PE natif Windows non tenté (nécessiterait Resource Hacker ou équivalent, pas d'outil Linux fiable identifié) |
| Animation de progression (points qui tournent) pendant la copie | `CONCEPT ONLY` | Très difficile | Ressource compilée, idem ci-dessus |
| Pré-remplissage langue/région/clavier | `IMPLEMENTABLE` | Facile | `autounattend.xml` à la racine de l'ISO — mécanisme Microsoft standard et documenté, non exploité pour l'instant |
| Saut d'écrans (licence, choix édition) via réponses automatiques | `IMPLEMENTABLE` | Facile | `autounattend.xml`, idem |
| Logo/watermark additionnel sur le fond Setup (au-dessus du dégradé) | `PARTIAL` (texte fait, logo volontairement pas fait) | Facile | `prepare_installer_background.py` supporte `--logo`, mais **testé et rejeté** (26/09/2026) : `furax-wave-primary.jpg` a déjà un élément graphique en forme de grille intégré par l'artiste original (voir `assets/wallpapers/CREDITS.md`), qui se chevauche visuellement avec `windows12-logo-fanmade.png` une fois recadré à 1024×768 — constaté en inspectant l'image générée (Read tool), pas supposé. Le texte seul ("Windows 12") est utilisé à la place, la source est aussi recadrée (`--crop-right-frac`) pour exclure cet élément intégré. |

---

## 🗂️ Éditions multiples dans une seule ISO (Pro/Home/Entreprise/...)

Demande explicite de FuraxDev (18/10/2026) : "Windows 12 Pro, Home, S, Famille, Entreprise"
dans une seule ISO, comme une vraie ISO Windows officielle qui laisse choisir l'édition au
Setup.

| Fonctionnalité | État | Faisabilité | Implémentation |
|---|---|---|---|
| Personnaliser plusieurs éditions réelles (Home/Pro/Enterprise/...) dans la même ISO finale | `IMPLEMENTED` (mécanisme), rendu réel au boot `UNCONFIRMED` | Facile une fois le bon index trouvé | `--editions Home,Pro,Enterprise` sur `build.sh` : `builder/tools/resolve_wim_indices.py` lit `wimlib-imagex info` et résout chaque nom demandé en index réel, par correspondance EXACTE `"Windows 11 <Edition>"` (jamais de numéro d'index codé en dur — ça varie selon l'ISO/langue, et jamais de variante approximative type "Home N"/"Pro for Workstations" choisie par erreur). `build.sh` boucle ensuite tout le pipeline de personnalisation (modules 30 à 50 : montage, debranding, thème, etc.) une fois par index résolu, puis assemble une seule ISO finale contenant toutes les éditions demandées. **Vérifié réellement** (18/10/2026) sur un faux WIM multi-images construit pour le test : résolution correcte (Home→1, Pro→3, Enterprise→6, en évitant bien les variantes N/Workstations), boucle exécutée pour les 3 index, fichier marqueur confirmé présent DANS chacun des 3 index après le cycle complet montage→personnalisation→démontage/commit (vérifié par extraction directe, pas supposé). |
| Édition "S" | `CONCEPT ONLY` | Très difficile, risqué | Il n'existe **aucune image "Windows 11 S"** dans l'ISO officielle (Windows 10 S a été abandonné ; Windows 11 n'a qu'un **S Mode**, un bascule de policy à l'intérieur de Home/Pro, pas un index séparé). `resolve_wim_indices.py` échoue proprement (liste les éditions réellement disponibles) si on lui demande "S" — comportement voulu, pas un bug. Activer un vrai S Mode demanderait de manipuler les policies d'intégrité de code (Code Integrity Policy / WDAC) qui bloquent l'exécution de tout logiciel hors Microsoft Store — risque réel de verrouiller le système si c'est mal fait offline, et Microsoft ne documente pas de bascule officielle vers S Mode par simple édition de registre (seulement la sortie, pas l'entrée). Non tenté. |
| Édition "Famille" | `CONCEPT ONLY` | N/A | Ce n'est pas une édition Windows — "Famille"/"Family" existe pour Xbox Game Pass ou Microsoft 365, jamais comme SKU du système d'exploitation Windows lui-même. Pas d'index à résoudre, pas de mapping arbitraire inventé. |

---

## 🤖 Cortana — assistant local (nouvelle techno, 29/10/2026)

Demande explicite de FuraxDev : "on refait Cortana ! et on fait qu'il a pas besoin de co[nnexion]", puis "il peut lancer des commandes, contrôler l'écran" — avec validation explicite que ce soit confirmable action par action, jamais autonome (choix fait via question posée à l'utilisateur, pas deviné).

| Fonctionnalité | État | Faisabilité | Implémentation |
|---|---|---|---|
| Assistant conversationnel 100% local (aucun appel réseau) | `PARTIAL` (inférence réelle vérifiée, UI/raccourci au boot `UNCONFIRMED`) | Moyenne | `apps/cortana/` : app C#/.NET 8 WPF + [LLamaSharp](https://github.com/SciSharp/LLamaSharp) (binding de llama.cpp, licence MIT) pour l'inférence. Charge un modèle `.gguf` fourni par l'utilisateur (jamais embarqué dans l'ISO — voir plus bas) depuis `%LOCALAPPDATA%\Cortana\models\`. **Vérifié réellement** (29/10/2026) : chargement d'un vrai modèle GGUF (TinyStories-656K, licence Apache-2.0, utilisé uniquement comme test de fumée) et génération réelle de texte via l'API exacte utilisée par l'app (`LLamaWeights.LoadFromFile` → `CreateContext` → `InteractiveExecutor.InferAsync`) — testé sur Linux faute de pouvoir booter du Windows ici (llama.cpp est multiplateforme, donc la logique est prouvée ; le chargement natif spécifique à Windows via le publish self-contained reste `UNCONFIRMED`). Compilation win-x64 confirmée (exécutable PE32+ réel). |
| Exécution de commandes / contrôle clavier-souris proposés par l'assistant | `IMPLEMENTED` (mécanisme de confirmation), exécution réelle `UNCONFIRMED` | Moyenne | `ActionProtocol.cs` : le modèle propose une action via une balise texte (`[ACTION:RUN]...[/ACTION]`, `[ACTION:TYPE]`, `[ACTION:CLICK]`, etc.) — jamais exécutée automatiquement. L'UI affiche une carte "⚠ <description exacte de l'action>" avec boutons Confirmer/Annuler ; seul un clic sur Confirmer déclenche `NativeMethods.TypeText`/`ClickAt`/`MoveMouse` (SendInput, API Win32 publique) ou `Process.Start` (commande shell / lancement d'appli). Choix explicite de FuraxDev (question posée, réponse : "Validation avant chaque action") plutôt qu'une exécution autonome — un petit modèle local quantifié peut halluciner une commande destructrice. |
| Raccourci clavier global (Ctrl+Maj+F) pour afficher/masquer la fenêtre | `IMPLEMENTED` (mécanisme), rendu réel `UNCONFIRMED` | Facile | `RegisterHotKey`/`WM_HOTKEY` (API Win32 standard), identique en principe au mécanisme déjà utilisé dans `apps/taskbar`. |
| Fourniture du modèle de langage | `PLANNED` (manuel, volontairement) | N/A | Aucun fichier `.gguf` n'est téléchargé ni déposé automatiquement par ce projet — ni par le module de build, ni par l'app elle-même à l'exécution. Embarquer des poids de modèle dans l'ISO gonflerait le WIM de centaines de Mo à plusieurs Go et soulèverait sa propre question de distribution/licence, distincte du code (100% du projet + dépendances MIT) déposé par `builder/modules/48d-cortana-experimental.sh`. L'utilisateur fournit son propre modèle sous licence libre (ex. Qwen2.5-0.5B-Instruct-GGUF ou Phi-3-mini, Apache-2.0/MIT) dans `%LOCALAPPDATA%\Cortana\models\`. |

Flag de profil `cortana_experimental`, désactivé par défaut partout (même pattern que `taskbar_floating_pill_experimental`/`setup_wizard_experimental`). Module : `builder/modules/48d-cortana-experimental.sh`.

## 🧭 Browser Identity — User-Agent "Windows 12" (nouvelle techno, 12/12/2026)

Demande explicite de FuraxDev : "Add un truc pr modifier les infos du navigateur" —
précisé ensuite : User-Agent + infos système affichées par le navigateur, pour tous les
navigateurs (Edge préinstallé, Chrome/Firefox si l'utilisateur les installe).

| Fonctionnalité | État | Faisabilité | Implémentation |
|---|---|---|---|
| Extension qui réécrit User-Agent / Client Hints en "Windows 12" | `TESTED` (logique) / `PARTIAL` (déploiement) | Moyenne | `apps/browser-identity/extension/` : extension Manifest V3 (compatible Edge/Chrome). `navigator-override.js` injecté en `"world": "MAIN"` (piège réel rencontré : un content script en isolated world a sa PROPRE copie de `navigator`, le modifier n'a aucun effet visible côté page — corrigé en passant au world principal) réécrit `navigator.userAgent`/`appVersion` (regex sur "Windows NT x.y") et `navigator.userAgentData` (platform/platformVersion via Client Hints). `rules.json` (declarativeNetRequest) réécrit aussi l'en-tête HTTP `User-Agent` envoyé aux serveurs. **Vérifié réellement** (12/12/2026) avec le vrai binaire Chromium de ce sandbox (`/opt/pw-browsers/chromium` via Playwright) : extension chargée (`--load-extension`), page de test + mini serveur HTTP local confirmant les 4 signaux (`navigator.userAgent`, `navigator.appVersion`, en-tête HTTP reçu côté serveur, `userAgentData.platform`/`platformVersion`) à "Windows 12" — test réel avec requête HTTP réelle, pas une relecture de code. |
| Installation automatique dans Edge (sans clic) | `CONCEPT ONLY` (pour cette version) | Difficile | Nécessiterait de packager l'extension en `.crx` signé (format CRX3 : conteneur protobuf + signature RSA) puis de la force-installer via la policy `HKLM\...\Edge\ExtensionSettings`. Volontairement PAS tenté : recréer le format CRX3 de zéro sans pouvoir vérifier le résultat dans un vrai Edge démarré ferait courir le risque de produire un paquet subtilement invalide qui semblerait correct ici mais échouerait silencieusement au boot. À la place : `builder/modules/48e-browser-identity-experimental.sh` dépose l'extension prête à l'emploi dans `C:\Windows12\browser-extension\` + autorise la policy `ExtensionDeveloperModeAllowed`=1 (Edge, et tentative best-effort pour Chrome). Il reste **1 clic manuel** documenté (`LISEZ-MOI.txt` déposé dans le même dossier) : edge://extensions → Mode développeur → Charger l'extension non empaquetée. |
| Firefox | `PLANNED` | Moyenne | Même logique JS réutilisable (WebExtensions standard), mais Firefox n'est pas préinstallé sur Windows et son mécanisme de policy (`policies.json` dans le dossier d'installation) ne peut pas être préparé à l'avance puisque ce dossier n'existe pas tant que Firefox n'est pas installé — non implémenté pour l'instant. |

Flag de profil `browser_identity_experimental`, désactivé par défaut partout (même pattern que les autres modules expérimentaux). Module : `builder/modules/48e-browser-identity-experimental.sh`.

## 🧑‍💻 Furax OOBE — notre propre écran de premier login (nouvelle techno, 12/12/2026)

Demande explicite de FuraxDev : "il nous faut le setup.exe personnalisé et le OOBE
personnalisé", puis "Justement on modifie le OBBE.exe !" (refusé pour le vrai binaire,
mêmes raisons que `setup.exe`/`SetupPlatform.exe` — composant signé Microsoft, un bug y
laisserait l'utilisateur avec un Windows fraîchement installé et bloqué, non testable ici
même avec des runners Windows GitHub Actions puisque ce sont des VM déjà installées, pas
des machines fraîches rebootables en vrai OOBE).

| Fonctionnalité | État | Faisabilité | Implémentation |
|---|---|---|---|
| Rendre le vrai OOBE Windows invisible (compte auto-créé, écrans sautés) | `PARTIAL` | Facile (mécanisme), rendu réel incertain | `assets/unattend/autounattend.xml` : `HideOnlineAccountScreens`/`HideOEMRegistrationScreen`/`HideWirelessSetupInOOBE`/`HideEULAPage` + compte local "User" auto-créé. Fichier XML validé bien formé à chaque build (`43-autounattend.sh`). **Comportement réel au boot `UNCONFIRMED`** — un premier test de boot réel (12/12/2026, TCG logiciel faute de KVM/accélération matérielle dans cet environnement) a confirmé que le firmware UEFI lit correctement le système de fichiers de l'ISO (CD-ROM monté, FS0 visible dans le Shell EFI), mais n'a PAS pu confirmer l'exécution automatique de la chaîne de boot El Torito dans le temps imparti (IDE émulé très lent sous TCG sans accélération matérielle) — ni confirmer ni infirmer le comportement d'autounattend.xml lui-même, qui intervient plus loin dans le processus. |
| Notre propre écran de bienvenue/personnalisation (remplace visuellement l'OOBE pour l'utilisateur) | `PARTIAL` (compilation vérifiée), rendu réel `UNCONFIRMED` | Moyenne | `apps/oobe-welcome/` : app C#/.NET 8 WPF (même approche sans XAML que les autres apps du projet). Lancée par `scripts/first-logon/FirstLogon.ps1` (RunOnce, module 41) si l'exe est présent, avec repli sur un simple message si absent. **Compilation vérifiée réellement** : `dotnet build` et `dotnet publish -r win-x64 --self-contained` réussissent, exécutable PE32+ Windows réel confirmé via `file`. |
| Écran "Personnaliser" : thème clair/sombre, couleur d'accent, fond d'écran (+ aperçu EN DIRECT de la fenêtre) | `IMPLEMENTED` (mécanisme), application réelle `UNCONFIRMED` | Moyenne | `apps/oobe-welcome/Native/NativeMethods.cs` : thème clair/sombre et `ColorPrevalence` via les MÊMES clés registre que `46-theme.sh` (déjà validées par `hivexget` sur une vraie ISO générée) ; couleur d'accent via `HKCU\Software\Microsoft\Windows\DWM\AccentColor`/`ColorizationColor` (clé communautairement documentée, PAS une ADMX officielle — honnêtement moins solide que les clés de thème) ; fond d'écran réel via `SystemParametersInfo` (API Win32 publique standard), 4 choix dont 3 fonds "vagues" **générés procéduralement** (voir ci-dessous) pour éviter tout souci de licence. Ajout du 17/12/2026 : `OobeChrome.SetPreviewBackground` bascule EN DIRECT le fond de notre propre fenêtre au clic (vidéo 04:03 : "le fond d'écran global change de teinte en direct pendant la prévisualisation"), en plus du vrai fond Windows. Ces écrans ÉCRIVENT réellement (pas une simulation visuelle), mais rien de tout ça n'a pu être observé sur un Windows réellement démarré dans cet environnement. |
| Fonds d'écran additionnels 100% originaux (pas de dérivé d'image sous licence tierce) | `IMPLEMENTED` | Facile | `gen_wallpapers.py` (Pillow) génère 3 dégradés + bandes sinusoïdales, aucune ressource tierce — contrairement à `furax-wave-primary.jpg` (Wallhaven, licence incertaine pour la redistribution publique, voir `assets/wallpapers/CREDITS.md`), ces 3 nouveaux fichiers sont une création du projet, sans restriction. |
| Séquence OOBE complète façon vidéo (17/12/2026, demande explicite FuraxDev : "100% tous les écrans, même en double" pour Setup, "tout reproduire en détail" pour l'OOBE) | `PARTIAL` (compilation + publish vérifiés, PE32+ réel confirmé), rendu réel `UNCONFIRMED` | Moyenne | `apps/oobe-welcome/Screens/` étoffé de 3 à 14 écrans, chaînés dans `Program.cs` : Bienvenue → Nom de l'appareil → Région → Clavier → Perso/Pro → Personnaliser (thème/accent/fond, déjà réel) → Compte → PIN → Biométrie (anneau animé) → Bon retour (restaurer/nouvel appareil) → Personnaliser l'usage (Gaming/École/Famille/...) → OneDrive → Essai Microsoft 365 → Merci. **Tous les écrans ajoutés sont 100% visuels** : AUCUNE vraie authentification Microsoft (pas d'OAuth réel), AUCUN vrai fournisseur d'identification PIN/Windows Hello, AUCUNE vraie restauration de compte — le compte local réel reste celui créé en arrière-plan par `autounattend.xml`, sans doublon puisque ces écrans s'affichent APRÈS que Windows ait fini. Chaque écran porte un commentaire explicite rappelant qu'il est cosmétique. |

Flags de profil `oobe_welcome_experimental`, désactivé par défaut partout (nécessite aussi `first_logon` actif pour être lancé). Module : `builder/modules/48f-oobe-welcome-experimental.sh`.

## 🔤 Emojis et polices système (nouvelle techno, 12/12/2026)

Demande explicite de FuraxDev : "Des nouvelles polices / emojis !!" — après une tentative
avortée de créer des emojis 100% originaux (voir historique : bute sur un détail d'implémentation
du format CBDT/CBLC que la libfreetype de ce sandbox ne sait pas décoder, PNG non supporté),
pivot explicite vers "mes les emojis google" (réutiliser une vraie police existante plutôt
que d'en fabriquer une) + "crée un nouveau paramètre nommé Police d'écriture [Liste]".

| Fonctionnalité | État | Faisabilité | Implémentation |
|---|---|---|---|
| Police d'emojis Noto Color Emoji (remplace Segoe UI Emoji) | `PARTIAL` (vérifiée réellement en rendu), application au boot `UNCONFIRMED` | Facile | `builder/modules/48g-emoji-font-experimental.sh` : dépose `assets/fonts/NotoColorEmoji.ttf` (variante officielle "WindowsCompatible" du projet `googlefonts/noto-emoji`, licence SIL OFL 1.1) dans `Windows\Fonts`, l'enregistre, puis écrit `HKLM\...\FontSubstitutes\"Segoe UI Emoji"="Noto Color Emoji"` (mécanisme de substitution standard Windows, réversible, la vraie Segoe UI Emoji reste intacte sur disque). **Vérifié réellement** (12/12/2026) : chargement + rendu de 4 emojis couleur (😀🎉🚀❤️) obtenus via FreeType et inspectés visuellement — a nécessité de forcer le chargement de la libfreetype SYSTÈME de ce sandbox (celle fournie par le paquet Python `freetype-py` manque le support PNG, nécessaire aux formats CBDT ; confirmé indépendamment sur notre propre tentative de police ET sur ce vrai fichier Google, donc limite de l'environnement, pas du fichier). |
| Polices système alternatives Inter / Manrope (remplace Segoe UI) | `PARTIAL` (polices vérifiées réellement en rendu), application réelle `UNCONFIRMED` | Moyenne | `builder/modules/48h-font-family-experimental.sh` : dépose `assets/fonts/Inter.ttf`/`Manrope.ttf` (Google Fonts, licence SIL OFL 1.1, polices variables récupérées depuis `google/fonts`) dans `Windows\Fonts` + les enregistre — **mais n'active rien par défaut** (contrairement à l'emoji : backlog #89 prévenait du risque de casse d'UI si imposé globalement). **Vérifié réellement** : chargement + rendu de texte avec les deux polices via FreeType/Pillow, résultat inspecté visuellement. |
| Contrôle "Police d'écriture [Liste]" dans l'écran Personnaliser | `IMPLEMENTED` (mécanisme), application réelle `UNCONFIRMED` | Facile | `apps/oobe-welcome/Screens/Personalize.cs` : liste déroulante (Segoe UI par défaut / Inter / Manrope) à côté des contrôles thème/accent/fond d'écran. Sélectionner une police appelle `NativeMethods.SetSystemFontSubstitute` qui écrit `HKCU\...\FontSubstitutes\"Segoe UI"` (clé HKCU, pas HKLM — n'affecte que l'utilisateur courant, aucun droit admin nécessaire) ; "Segoe UI (par défaut)" supprime la valeur plutôt que d'en écrire une (retour au stock, pas une resimulation). |
| Emojis 100% originaux Furax (dessinés par le projet) | `ABANDONNÉ` (12/12/2026) | — | Tentative réelle : 4 emojis dessinés (Pillow, `gen_emojis.py` — fichiers non conservés), police CBDT/CBLC construite à la main avec les vraies classes fontTools (`E_B_L_C_`/`C_B_D_T_`, pas une réimplémentation du format binaire). La police compilait et se relisait (cmap/strikes corrects), mais le rendu final (décompression PNG) échouait avec "unimplemented feature" dans CE sandbox — diagnostiqué comme une limite de la libfreetype fournie par le paquet Python local (confirmé en reproduisant exactement la même erreur sur le vrai fichier Google Noto Color Emoji), pas un défaut de notre police. Abandonné sur demande explicite de l'utilisateur au profit de Noto Color Emoji (ligne ci-dessus), plutôt que de continuer à déboguer un problème d'outillage local sans lien avec Windows lui-même. |

Flags de profil `emoji_font_experimental` et `font_family_experimental`, désactivés par défaut partout. Modules : `builder/modules/48g-emoji-font-experimental.sh` et `48h-font-family-experimental.sh`.

## ⚙️ Furax Settings — notre propre panneau de réglages (nouvelle techno, 12/12/2026)

Demande explicite de FuraxDev : "faut faire les settings (Win+I) personnalisé" ->
précisé "je parle de Paramètres Windows je veux le restyler" -> insisté "ON MODIFIE LE
SETTINGS.EXE ET ON FAIT ENORMEMENT DE TESTS" — refusé pour le vrai binaire
(`SystemSettings.exe`, paquet MSIX signé Microsoft, même ligne rouge que
`setup.exe`/`SetupPlatform.exe`/`oobe.exe` tenue depuis le début du projet : aucun volume de
tests ne compense l'absence totale de moyen de vérifier un patch sur un composant signé sans
boot Windows possible dans cet environnement). Implémenté à la place : une app séparée,
jamais une interception ni un remplacement du vrai Win+I.

| Fonctionnalité | État | Faisabilité | Implémentation |
|---|---|---|---|
| Panneau "Furax Settings" (nav latérale + pages, style vagues/cartes vitrées) | `PARTIAL` (compilation vérifiée), rendu réel `UNCONFIRMED` | Moyenne | `apps/settings/` : app C#/.NET 8 WPF, 3 pages (Personnalisation / Applications Furax / À propos), nav latérale façon vrai Settings. **Compilation vérifiée réellement** : `dotnet build`/`dotnet publish -r win-x64 --self-contained` réussissent, exécutable PE32+ Windows réel confirmé via `file`. |
| Page Personnalisation (thème, accent, fond d'écran, police) | `IMPLEMENTED` (mécanisme, mêmes clés que `apps/oobe-welcome`) | Facile | Réutilise exactement les mêmes écritures registre déjà réelles/vérifiées ailleurs dans le projet (`46-theme.sh`, `SystemParametersInfo`, `FontSubstitutes`) — accessibles ici À TOUT MOMENT, pas juste une fois au premier login. |
| Page Applications Furax (bascules démarrage auto Cortana/Taskbar) | `IMPLEMENTED` (mécanisme) | Facile | Ajoute/retire la clé `HKCU\...\Run` correspondante selon l'état de la case à cocher (lu à l'ouverture via `IsAppAutostartEnabled`) — ne lance/n'arrête rien tout de suite, effectif au prochain login. |
| Accroche (raccourci bureau) | `IMPLEMENTED` (mécanisme) | Facile | `.bat` texte déposé sur le Bureau public (même pattern que les raccourcis déjà utilisés dans ce projet), lance `C:\Windows12\settings\FuraxSettings.exe`. Le vrai Win+I n'est ni intercepté ni modifié — reste accessible normalement à côté. |

Flag de profil `settings_experimental`, désactivé par défaut partout. Module : `builder/modules/48i-settings-experimental.sh`.

## 🧩 Restyle de setup.exe (le vrai) — texte de la barre de progression (nouvelle techno, 13/12/2026)

Demande explicite de FuraxDev ("Mais ducoup vu que c légal on peux modifier les fichiers
(obbe.exe, setup.exe..) vu que c autorisé si c pa revendu (en + je teste tjrs en VM)",
confirmé par "Aze"). Contrairement à `SystemSettings.exe`/`oobe.exe` (ressources `.pri`
compilées, aucun raccourci texte clair trouvé), investigation réelle (`pefile`) a confirmé
que `sources/setup.exe` (le vrai moteur d'installation, 345 624 octets) contient une table
`RT_STRING` Win32 classique (STRINGTABLE), éditable par le même principe déjà validé dans
le labo de debranding "aggressive" : remplacement à **longueur UTF-16 strictement
identique**, aucun décalage d'offset, aucune table à recalculer.

Constat important fait en cours de route : l'ISO étant fr-fr, Windows affiche en priorité
le texte de `sources/fr-FR/Setup.exe.mui` (ressource localisée), pas celui de `setup.exe`
lui-même — patcher uniquement l'anglais n'aurait eu aucun effet visible sur cette image.
Les deux fichiers ont donc été patchés.

| Fonctionnalité | État | Faisabilité | Implémentation |
|---|---|---|---|
| Restyle de `sources/setup.exe` (5 chaines : "Please wait"/"Setup is copying temporary files"/"Setup is starting"/"Install Windows" x2) | `PARTIAL` (patch appliqué + re-parsé par `pefile` sans avertissement, taille fichier identique au octet près), rendu réel au boot `UNCONFIRMED` | Faible (méthode éprouvée) | `builder/tools/patch_setup_strings.py` : localise chaque chaine dans la vraie table `RT_STRING` via `pefile`, remplace en place par un texte de même longueur UTF-16 exacte, "Windows 12" toujours écrit en toutes lettres (ex. "Install Windows" (15) -> "Get Windows 12." (15), jamais une abréviation type "Win12"). Seules les chaines visibles en usage normal sont touchées — les 22 messages d'erreur (ID 501-560 restants) sont volontairement laissés intacts (hors-scope, trop risqué à traduire/vérifier sans pouvoir déclencher l'erreur réelle). |
| Restyle de `sources/fr-FR/Setup.exe.mui` (4 chaines françaises, dont "Installer Windows" en double occurrence) | `PARTIAL` (patch appliqué, taille identique), rendu réel au boot `UNCONFIRMED` | Faible | `builder/tools/patch_setup_mui_strings.py` : la table `RT_STRING` de ce `.mui` n'est **pas** une STRINGTABLE Win32 "pure" (confirmé en tentant un parsing par bloc, qui produit un résultat illisible mêlant texte et métadonnées binaires) — plutôt que de modéliser ce format non documenté, le patch cherche directement la séquence d'octets UTF-16LE exacte de chaque chaine française connue et la remplace par une chaine de même longueur. |
| Intégration pipeline | `IMPLEMENTED` (mécanisme) | Facile | `builder/modules/48j-setup-exe-restyle-experimental.sh`, opère directement sur `$EXTRACT_DIR` (fichiers ISO en clair, pas besoin que `install.wim` soit monté) — testé en isolation avec de vrais fichiers extraits de l'ISO officielle (cas nominal + `setup.exe` absent + `$EXTRACT_DIR` absent + `--dry-run`, les 4 passent). |

**Signatures Authenticode** (vérifié `osslsigncode verify`) :
- `sources/setup.exe` porte une vraie signature Microsoft (SHA256, horodatage valide) —
  **invalidée par ce patch**, risque assumé, identique au compromis déjà accepté dans le
  labo de debranding "aggressive" (`docs/AGGRESSIVE_DEBRANDING_LAB.md`).
- `sources/fr-FR/Setup.exe.mui` **n'est pas signé** à l'origine (confirmé sur le fichier
  non modifié : "No signature found") — aucune invalidation pour ce fichier précis.

Flag de profil `setup_exe_restyle_experimental`, désactivé par défaut partout (absent de
tous les profils YAML existants, comme toutes les autres fonctionnalités `EXPERIMENTAL` de
ce document). Portée volontairement minimale : titre de fenêtre + barre de progression
uniquement, jamais le moteur d'installation lui-même (partitionnement, copie de fichiers,
etc.), jamais la chaîne de boot (bootmgr/winload/BCD/EFI, toujours exclue).

## 🎨 Restyle CSS du vrai OOBE (CloudExperienceHost) — ⚠️ risque le plus élevé du projet (nouvelle techno, 13/12/2026)

Seconde moitié du plan validé par FuraxDev ("Aze") en parallèle du restyle de `setup.exe`.
Contrairement à `SystemSettings.exe` (ressources `.pri` compilées, aucun raccourci trouvé),
investigation réelle a confirmé que le VRAI OOBE Windows (`Microsoft.Windows.
CloudExperienceHost`, trouvé dans `install.wim` à `Windows/SystemApps/...`) est une
application web (HTML/CSS/JS) empaquetée en AppX système — son fond d'écran et sa couleur
d'accent sont dans un vrai fichier texte CSS (`css/oobe-desktop.css`), éditable librement
(contrairement aux patchs PE, un fichier texte n'a pas de contrainte de longueur).

| Fonctionnalité | État | Faisabilité | Implémentation |
|---|---|---|---|
| Dégradé "Bleu nuit -> Violet" en fond (remplace le bleu uni `#005a9e` stock) + accent cohérent (remplace `#0078D4` sur bouton principal/anneau de focus/barre de progression/lien) | `PARTIAL` (CSS patché et **réellement rendu** via Chromium/Playwright — le vrai moteur de rendu HTML/CSS, pas une simulation — dégradé + bouton accent corrects, 265 règles CSS reconnues sans erreur), rendu réel au boot Windows `UNCONFIRMED` | Faible pour l'édition elle-même, **risque élevé pour l'intégrité du paquet** (voir ci-dessous) | `builder/tools/patch_oobe_css.py` : remplace les 2 fonds unis et les 4 usages de l'accent, mêmes teintes que `apps/oobe-welcome/Screens/Personalize.cs` ("Bleu nuit" #3B4EE0 / "Violet" #A78BFA), cohérent avec le "dégradé magenta/bleu" du concept vidéo. |
| Intégration pipeline | `IMPLEMENTED` (mécanisme) | Facile | `builder/modules/48k-oobe-css-restyle-experimental.sh`, opère sur `$MOUNT_DIR` (install.wim monté, module 30) — testé en isolation avec les vrais fichiers extraits du paquet réel (cas nominal + `$MOUNT_DIR` absent + paquet absent + `--dry-run`, les 4 passent). |

**⚠️ Pourquoi c'est le risque le plus élevé du projet, honnêtement :** le paquet
`Microsoft.Windows.CloudExperienceHost` est un AppX **signé** (`AppxSignature.p7x`
présent) avec une table de hachage par bloc (`AppxBlockMap.xml`). Modifier le CSS rend
ces deux fichiers incohérents avec le contenu réel — et il est **structurellement
impossible** de produire une signature Microsoft valide de remplacement (nécessiterait
leur clé privée). Ni `AppxBlockMap.xml` ni `AppxSignature.p7x` ne sont régénérés : ils
restent tels quels, désormais invalides pour quiconque les vérifierait. Conséquence
honnêtement **inconnue** (aucun précédent établi trouvé) : si Windows applique un contrôle
d'intégrité strict à ce composant précis lors de son lancement, l'écran pourrait refuser de
s'afficher ou l'installation rester bloquée à cette étape précise — à la différence de nos
propres apps (`apps/settings`, `apps/oobe-welcome`), où un échec n'empêche jamais
l'installation de se terminer.

Flag de profil `oobe_css_restyle_experimental`, désactivé par défaut partout. **À tester
UNIQUEMENT sur un instantané de VM jetable, jamais sur une installation réelle en cours ni
sur du matériel physique.**

## 🖱️ Curseur "Windows 12" (nouvelle techno, 20/12/2026)

Demande explicite de FuraxDev : "Ya le curseur personnalisé de la video ?" puis, après
confirmation de vouloir le reproduire, "Regarde dans la vidéo a koi ressemble le curseur
pr faire exactement pareil (au nanopixel près)". Fait réellement, pas estimé : extraction
d'une frame de `Windows_12.1.mp4` à t=15.5s (écran langue du Setup, fond "vagues" sans
dialogue superposé — seul moment où le curseur a pu être isolé proprement par détection de
pixels clairs), zoom 12x en rééchantillonnage NEAREST pour une lecture pixel par pixel.

| Fonctionnalité | État | Faisabilité | Implémentation |
|---|---|---|---|
| Curseur flèche (rôle "Arrow") reconstruit pixel par pixel | `IMPLEMENTED` (mécanisme + forme vérifiée contre la vidéo), rendu réel au boot `UNCONFIRMED` | Facile | Constat visuel exact : silhouette IDENTIQUE au pointeur flèche standard Windows (mêmes proportions), mais remplissage **blanc plein** (pas de contour noir comme le curseur stock) + **ombre portée douce** floutée (cohérent avec l'esthétique "cartes vitrées" du reste du projet). `builder/tools/gen_cursor.py` reconstruit cette forme (polygone + flou gaussien, Pillow) et écrit un vrai `.cur` Windows (format ICONDIR type=2, images PNG embarquées, writer binaire maison car Pillow 13.0 ne sait pas écrire de `.cur` avec hotspot) — `assets/cursors/furax-arrow.cur`, 3 tailles (32/48/64), confirmé "MS Windows cursor resource... hotspot @1x1" via `file`. |
| Activation (mécanisme natif, pas de patch) | `IMPLEMENTED` (mécanisme), rendu réel `UNCONFIRMED` | Facile | `builder/modules/48l-custom-cursor-experimental.sh` : dépose `furax-arrow.cur` dans `Windows\Cursors\` (même dossier que les curseurs stock) et écrit `HKCU\Control Panel\Cursors\Arrow` dans le profil Default (NTUSER.DAT, hérité par tout nouveau compte créé à l'OOBE) — exactement le mécanisme qu'utilise tout pack de curseurs tiers légitime, aucun patch de binaire signé. Testé en isolation avec le vrai fichier généré (cas nominal + hivex indisponible + `$MOUNT_DIR` absent + dry-run, tous passent). |

**⚠️ Portée volontairement limitée, par honnêteté** : SEUL le rôle "Arrow" (flèche normale)
a été vérifié contre la vidéo — c'est le seul moment où un curseur a pu être isolé
clairement dans les frames disponibles (texte blanc normalement présent ailleurs à l'écran
rend la détection par pixels clairs peu fiable). Les autres rôles (Main/Hand au survol d'un
lien, I-beam dans un champ de texte, Attente...) ne sont **pas fournis** : plutôt que
d'inventer une forme non vue dans la vidéo, ils restent ceux du thème Windows actif (`Control
Panel\Cursors` ne redéfinit que les rôles explicitement présents dans le registre — un rôle
non défini n'est simplement pas touché). Voir aussi backlog #87.

Flag de profil `custom_cursor_experimental`, désactivé par défaut partout.



Liste de fonctionnalités/idées supplémentaires envisageables pour le projet, au-delà de ce qui est directement inspiré de la vidéo concept. **Aucune de ces lignes n'est implémentée** sauf mention contraire — c'est un backlog de brainstorm, pas un plan engagé. Chaque catégorie suit la même règle d'honnêteté que le reste du document.

### ⚡ Performance & ressources système

| # | Idée | État | Note |
|---|---|---|---|
| 1 | Profil de build "léger" (moins de composants optionnels, WIM plus petit) | `PLANNED` | Voir `builder/profiles/lite.yaml` — juste ajouté, voir plus bas |
| 2 | Désactivation par défaut des apps préinstallées inutiles (bloatware Xbox/Office promo/etc.) | `PARTIAL` (21/12/2026) | Recadré : pas d'édition directe du WIM côté Linux (risque de corrompre le magasin de composants sans DISM). `scripts/first-logon/FirstLogon.ps1` : `Remove-AppxPackage` (profil courant) + `Remove-AppxProvisionedPackage -Online` (futurs comptes) sur une liste de ~18 paquets (Xbox, Solitaire, Office Hub, Bing News/Weather/Finance, Zune Music/Video, Get Help/Started, Mixed Reality, People, Votre téléphone) — chacun retiré indépendamment, non-fatal. Ne touche à aucun composant système (Store/Caméra/Photos/Calculatrice volontairement exclus). Vérifié par un vrai parse PowerShell 7.4.6 (0 erreur) — exécution réelle au premier login `UNCONFIRMED`. |
| 3 | Mode "batterie longue durée" pré-configuré (plan d'alimentation custom) | `PARTIAL` (21/12/2026) | `scripts/first-logon/FirstLogon.ps1` : duplique le plan "Équilibré" standard Windows (GUID `381b4222-...`, présent sur toute édition), le renomme "Windows 12 - Autonomie", resserre 3 réglages réels (`SUB_VIDEO/VIDEOIDLE`, `SUB_VIDEO/ADJBRIGHTNESSDC`, `SUB_SLEEP/STANDBYIDLE` — alias `powercfg` documentés, pas inventés), puis l'active. Vérifié par un vrai parse PowerShell 7.4.6 (0 erreur) — **exécution réelle au premier login `UNCONFIRMED`** (pas de Windows démarré dans cet environnement de dev), même limite que #77/#79/#84. |
| 4 | Détection auto de la RAM dispo côté VM de test et ajustement auto (déjà partiellement fait dans `launch-viewer.sh`) | `PARTIAL` | À généraliser (voir section resources ci-dessous) |
| 5 | Nettoyage auto des anciens builds/ISOs dans `build/_out` (éviter accumulation disque) | `IMPLEMENTED` | Flag `--clean-old-outputs` sur `build.sh` (voir `clean_old_outputs()` dans `builder/lib/common.sh`) : supprime `*.iso`, `*.iso.sha256`, `rapport-build-*.txt`, `*.rapport.txt`, `build-*.log` dans `build/_out` avant de démarrer, sans toucher à aucun autre fichier. Testé (motifs connus supprimés, fichier inconnu conservé) ; opt-in, désactivé par défaut pour ne jamais supprimer une ISO sans demande explicite. |
| 6 | Édition WIM "Core"/"Home" par défaut plutôt que Pro (empreinte disque installée plus faible) | `IMPLEMENTED` | **Déjà le comportement réel, vérifié dans les logs** : `--wim-index` par défaut = 1, et sur l'ISO Windows 11 25H2 EnglishInternational officielle, l'index 1 correspond bien à l'édition "Core" (confirmé dans `20-identify.sh` → "Édition détectée : ... / Core / ..." sur chaque build réel). `--wim-index N` reste disponible pour choisir une autre édition (Pro, etc.) si besoin. |
| 7 | Désactivation de la recherche indexée par défaut (moins de CPU/disque en fond) | `IMPLEMENTED` | `builder/modules/47-privacy-performance.sh` — ruche SYSTEM, `<ControlSetActif>\Services\WSearch\Start` = 4 (Désactivé, était 2/Automatique en stock). ControlSet actif détecté dynamiquement via `\Select\Default` (jamais codé en dur — une ruche SYSTEM démontée n'a pas de `CurrentControlSet`). Vérifié par écriture + relecture `hivexget` sur une vraie ISO générée (22/09/2026) : `Start=4` confirmé. |
| 8 | Superfetch/Prefetch désactivé pour SSD | `IMPLEMENTED` | `builder/modules/47-privacy-performance.sh` — même mécanisme que #7, `<ControlSetActif>\Services\SysMain\Start` = 4 (Désactivé, était 2/Automatique en stock). Vérifié par écriture + relecture `hivexget` sur une vraie ISO générée (22/09/2026) : `Start=4` confirmé. |
| 9 | Mode "faible RAM" désactivant les effets de transparence/animations automatiquement si <4 Go détectés | `PARTIAL` (21/12/2026) | `scripts/first-logon/FirstLogon.ps1` : détecte la RAM physique totale réelle via `Get-CimInstance Win32_ComputerSystem` (pas supposée), désactive `EnableTransparency` (profil courant) si <4 Go. **Scope réduit à la transparence seule** (pas les animations : la clé `UserPreferencesMask` qui les contrôle est un bitmask binaire risqué à écrire à la main sans vraie validation — laissé de côté plutôt que deviné). Vérifié par un vrai parse PowerShell 7.4.6 (0 erreur) — exécution réelle au premier login `UNCONFIRMED`. |
| 10 | Compression WIM plus agressive (LZMS) pour réduire la taille de l'ISO finale | `PLANNED` (testé manuellement 22/12/2026) | **Testé réellement** (`wimlib-imagex export --compress=LZMS` sur une édition du vrai `install.wim`, 25,8 Go de données → 6,2 Go) : fonctionne, mais coûte **17m55s réelles** (58m34s CPU, 4 threads) pour une seule édition — un vrai build multi-éditions serait considérablement plus long. Pas encore câblé dans le pipeline : un gain de taille pareil justifie un flag explicite opt-in (ex. `--compress=lzms` sur `build.sh`), pas un défaut silencieux qui allongerait chaque build de ~20 min par édition. |

### 🔒 Sécurité & confidentialité

| # | Idée | État | Note |
|---|---|---|---|
| 11 | Désactivation télémétrie par défaut (niveau "Basique" au lieu de "Complet") | `IMPLEMENTED` | `builder/modules/47-privacy-performance.sh` : `HKLM\Policies\Microsoft\Windows\DataCollection\AllowTelemetry`=1. Écrit + relu avec succès dans l'ISO générée (19/09/2026). Rendu réel non encore vérifié en VM. |
| 12 | Pare-feu avec profil "strict" par défaut | `PARTIAL` (21/12/2026) | `scripts/first-logon/FirstLogon.ps1` : `netsh advfirewall set allprofiles firewallpolicy blockinbound,allowoutbound` (politique native Windows Defender Firewall, bloque l'entrant non explicitement autorisé, aucune règle existante supprimée) + `state on`. Vérifié par un vrai parse PowerShell 7.4.6 (0 erreur) — exécution réelle au premier login `UNCONFIRMED`. |
| 13 | Compte local par défaut à l'OOBE (pas de compte Microsoft forcé) | `IMPLEMENTED` (20/12/2026) | Déjà en place via `HideOnlineAccountScreens` + `<LocalAccounts>`. Complété : `HKLM\SYSTEM\Setup\OOBE\BypassNRO`=1 ajouté dans `assets/unattend/autounattend.xml` (passe windowsPE, même mécanisme `RunSynchronousCommand` que LabConfig) — sans cette clé, Windows 11 Home bloque l'OOBE tant qu'aucune connexion réseau n'est active, ce qui forcerait un compte Microsoft avant même d'atteindre l'écran que `HideOnlineAccountScreens` saute. XML validé bien formé (`xmllint`). Rendu réel au boot `UNCONFIRMED`, même limite que le reste d'`autounattend.xml`. |
| 14 | Désactivation Cortana/Copilot au premier démarrage | `PARTIAL` | Copilot déjà couvert par #61 (`TurnOffWindowsCopilot`). Cortana (l'app dédiée) a été retirée nativement de Windows 11 25H2 — il n'y a plus rien à désactiver côté Cortana sur cette version. |
| 15 | Windows Defender pré-configuré en mode "silencieux" (moins de popups) | `IMPLEMENTED` | `builder/modules/47-privacy-performance.sh` : `HKLM\Policies\Microsoft\Windows Defender Security Center\Notifications\DisableNotifications`=1 (ADMX `WindowsDefenderSecurityCenter.admx`, policy standard). Ne touche que les notifications visuelles, pas la protection elle-même. Vérifié par écriture + relecture `hivexget` sur une vraie ISO générée (22/09/2026). |
| 16 | Chiffrement BitLocker proposé (pas forcé) dès l'installation | `PARTIAL` (20/12/2026) | Recadré : le builder OFFLINE ne peut pas savoir si la machine cible a un TPM, mais `FirstLogon.ps1` tourne sur la vraie machine et vérifie le vrai état (`Get-Tpm`) avant de proposer quoi que ce soit — jamais forcé, une boîte de dialogue demande confirmation, clé de récupération toujours sauvegardée sur le Bureau avant chiffrement. Vérifié par un vrai parse PowerShell 7.4.6 (0 erreur), **et confirmé sur un vrai Windows** (job CI `windows-runtime-tests`, 20/12/2026) : les cmdlets `Get-Tpm`/`Get-BitLockerVolume`/`Enable-BitLocker`/`Add-BitLockerKeyProtector` existent bien et `Get-Tpm` s'exécute sans exception. **Exécution réelle au premier login (le flux complet avec la boîte de dialogue et le chiffrement effectif) reste `UNCONFIRMED`** — et sur une machine sans TPM (cas réel de FuraxDev), le bloc entier est silencieusement ignoré, comportement voulu. |
| 17 | Blocage des apps "suggérées" dans le Menu Démarrer (pub) | `IMPLEMENTED` | `builder/modules/47-privacy-performance.sh` : `ContentDeliveryManager\SubscribedContent-338388Enabled`=0 (profil Default). Écrit + relu avec succès. |
| 18 | Nettoyeur de permissions apps (audit visuel des accès caméra/micro) | `PLANNED` | App tierce (`apps/`) |
| 19 | Mode "invité sécurisé" (session éphémère qui efface tout à la fermeture) | `CONCEPT ONLY` | Windows 11 a retiré le compte Invité natif ; recréation via script complexe et fragile |
| 20 | VPN/Proxy système pré-configurable via profil de build | `PLANNED` | Registre réseau, offline |

### 🎮 Jeux & performance graphique

| # | Idée | État | Note |
|---|---|---|---|
| 21 | Mode Jeu activé par défaut | `IMPLEMENTED` | `builder/modules/47-privacy-performance.sh` : `GameBar\AllowAutoGameMode`=1 (profil Default). Écrit + relu avec succès. |
| 22 | Enregistrement en arrière-plan Game Bar désactivé (préférence perf) | `IMPLEMENTED` | `builder/modules/47-privacy-performance.sh` : `GameConfigStore\GameDVR_Enabled`=0 (profil Default) — clé réellement implémentée, différente d'`AppCaptureEnabled` initialement envisagé (même effet recherché : moins d'enregistrement en fond). Écrit + relu avec succès. |
| 23 | Overlay FPS natif activé | `PLANNED` (recherché 20/12/2026) | Aucune clé de registre fiable trouvée pour ce bouton précis (uniquement des clés GameDVR/capture, qui contrôlent autre chose) — recherche faite, mais honnêtement non résolue, pas de valeur devinée. |
| 24 | Profil GPU "performance" par défaut (plutôt qu'équilibré) | `PLANNED` | Dépend du fabricant GPU (Intel/AMD/NVIDIA), pas uniforme |
| 25 | Auto-HDR activé par défaut | `IMPLEMENTED` (20/12/2026) | `builder/modules/47-privacy-performance.sh` : `HKCU\Software\Microsoft\DirectX\UserGpuPreferences\DirectXUserGlobalSettings` (REG_SZ) = `"SwapEffectUpgradeEnable=1;AutoHDREnable=1;"` — clé non documentée officiellement par Microsoft mais confirmée par plusieurs sources communautaires concordantes sur le nom/format exact. **Écrit ET relu avec succès sur un vrai `NTUSER.DAT` extrait de l'ISO officielle** (pas juste une simulation), **et la clé elle-même confirmée acceptée par un vrai moteur de registre Windows** (job CI `windows-runtime-tests`, 20/12/2026 : écriture + relecture sous `HKCU:` sur un runner `windows-latest`). N'a d'effet que sur un affichage HDR réellement détecté — inoffensif sinon. |
| 26 | VRR (Variable Refresh Rate) activé par défaut si supporté | `PLANNED` (recherché 20/12/2026) | Recherché mais PAS implémenté : les sources communautaires se contredisent sur le nom de la valeur (`DirectXUserGlobalSettings` vs `VRROptimzeEnable`), aucune confirmée officiellement — risque d'écrire une clé fausse, donc laissé de côté plutôt que deviner. |
| 27 | Optimisation plein écran désactivée par défaut (moins de latence input) | `IMPLEMENTABLE` | Registre par app, complexe à généraliser |
| 28 | Raccourci "Mode Jeu" (bascule rapide perf) dans la barre des tâches | `PLANNED` | Nécessiterait une mini-app tierce |
| 29 | Détection auto GPU et suggestion de pilotes à jour au premier boot | `CONCEPT ONLY` | Hors du périmètre offline du builder |
| 30 | Wallpaper dynamique réactif au FPS (concept gadget) | `CONCEPT ONLY` | Idée gadget, pas de mécanisme Windows natif pour ça |

### 🗂️ Productivité & multitâche

| # | Idée | État | Note |
|---|---|---|---|
| 31 | Bureaux virtuels nommés/thémés par défaut (Travail/Perso/Jeux) | `IMPLEMENTABLE` | Natif Win11, config possible via script post-install |
| 32 | Raccourcis clavier custom pré-configurés (façon "shortcuts") | `PLANNED` | Registre `HKCU\...\Keyboard Layout` |
| 33 | PowerToys pré-installé et pré-configuré (FancyZones, etc.) | `PARTIAL` (20/12/2026) | Recadré : le builder OFFLINE (cette machine Linux) n'a pas d'accès direct à `github.com/microsoft/PowerToys` pour embarquer l'installeur dans l'ISO — mais `FirstLogon.ps1` tourne sur la vraie machine cible, avec un vrai accès internet, et télécharge l'installeur officiel via l'API GitHub des releases (résout le nom de fichier exact de la version courante) puis l'installe silencieusement (`PowerToysUserSetup-*.exe /install /quiet /norestart`, niveau utilisateur). Vérifié par un vrai parse PowerShell 7.4.6 (0 erreur), **et la résolution de l'URL confirmée réelle sur un vrai Windows** (job CI `windows-runtime-tests`, 20/12/2026 : `Invoke-RestMethod` contre l'API GitHub des releases, asset `PowerToysUserSetup-*-x64.exe` effectivement trouvé — installation elle-même volontairement pas lancée en CI pour ne pas ralentir le job). Non-fatal si offline au premier login. **Préconfiguration (FancyZones, etc.) PAS encore faite** (reste `PLANNED`) — seule l'installation est couverte pour l'instant. **Exécution réelle au premier login `UNCONFIRMED`**, même limite que #77/#79/#84. |
| 34 | Presse-papiers multi-éléments activé par défaut | `IMPLEMENTED` | `builder/modules/47-privacy-performance.sh` : `Clipboard\EnableClipboardHistory`=1 (profil Default). Écrit + relu avec succès. |
| 35 | Snap Layouts avec préréglages custom (grilles) | `CONCEPT ONLY` | Windows ne permet pas de définir des grilles Snap custom nativement |
| 36 | Barre des tâches multi-écrans avec réglages indépendants | `IMPLEMENTABLE` (confirmé natif, 20/12/2026) | Réglage natif Windows 11 existant (Paramètres > Système > Affichage > Multi-écrans / Barre des tâches), accessible sans aucune action du builder — rien à implémenter côté projet, juste à documenter que ce n'est pas désactivé. |
| 37 | Mode "focus"/Ne pas déranger programmable par horaire | `IMPLEMENTABLE` | Natif Win11 (Focus Assist), config par défaut possible |
| 38 | Widget "notes rapides" épinglable au bureau | `PLANNED` | App tierce légère |
| 39 | Historique du presse-papiers synchronisé (opt-in) | `IMPLEMENTED` (préparation, 20/12/2026) | `builder/modules/47-privacy-performance.sh` : `HKCU\Software\Microsoft\Clipboard\EnableCloudClipboard`=1 + `CloudClipboardAutomaticUpload`=1 (profil Default, clés confirmées par plusieurs sources communautaires concordantes, non documentées officiellement). **Écrit ET relu avec succès sur un vrai `NTUSER.DAT` extrait de l'ISO officielle, et les deux clés confirmées acceptées par un vrai moteur de registre Windows** (job CI `windows-runtime-tests`, 20/12/2026, écriture sous `HKCU:` sur un runner `windows-latest`). Reste inerte tant qu'aucun compte Microsoft n'est connecté (le compte local créé par `autounattend.xml` n'en a pas) — documenté comme tel. |
| 40 | Terminal Windows pré-configuré avec thème (couleurs, police) | `PARTIAL` (20/12/2026) | `assets/terminal/settings.json` : vrai schéma de couleurs "Windows 12" (mêmes teintes Bleu nuit/Violet/Magenta/Turquoise que `apps/oobe-welcome`), police Cascadia Mono, transparence Acrylic. `builder/modules/48m-terminal-theme-experimental.sh` le dépose dans le profil Default (`Packages\Microsoft.WindowsTerminal_8wekyb3d8bbwe\LocalState\settings.json`). JSON validé réellement (`json.load`), testé en isolation. **Rendu réel `UNCONFIRMED`** : Windows Terminal est une app empaquetée (AppX/MSIX) dont le dossier `LocalState` est normalement créé avec des ACL spécifiques à son AppContainer au premier lancement réel — un dépôt manuel avant ce premier lancement peut fonctionner ou être ignoré, aucun précédent établi trouvé pour ce cas précis. Flag `terminal_theme_experimental`, désactivé par défaut. |

### ♿ Accessibilité

| # | Idée | État | Note |
|---|---|---|---|
| 41 | Contrastes élevés en option pré-visible dans le sélecteur de thème | `IMPLEMENTABLE` | Natif Win11 |
| 42 | Narrateur avec voix française par défaut si langue FR détectée | `IMPLEMENTABLE` (confirmé natif, 20/12/2026) | Comportement natif Windows 11 automatique selon la langue d'installation — rien à coder côté builder, déjà couvert par le choix de langue fr-FR de l'ISO. |
| 43 | Curseur agrandi par défaut en option facile d'accès à l'OOBE | `IMPLEMENTABLE` | Natif Win11, réglage OOBE |
| 44 | Sous-titres système activés par défaut sur médias | `IMPLEMENTABLE` | Natif Win11 |
| 45 | Mode "lecture facile" (police plus grande, espacement) en un clic | `PLANNED` | Combo de réglages existants, pas de bouton unique natif |
| 46 | Reconnaissance vocale système pré-activée | `IMPLEMENTABLE` | Natif Win11, opt-in |
| 47 | Filtres de couleur (daltonisme) accessibles depuis Quick Settings | `PARTIAL` | Natif dans Paramètres, pas dans Quick Settings par défaut |
| 48 | Zoom d'écran avec raccourci dédié | `PLANNED` | Registre raccourcis |
| 49 | Retour haptique clavier virtuel renforcé | `CONCEPT ONLY` | Dépend du matériel, pas pilotable de façon fiable |
| 50 | Thème audio (sons système) pensé accessibilité (sons distincts) | `PLANNED` | Pack de sons `.wav` custom, mécanisme natif de thème sonore |

### 🌐 Réseau & connectivité

| # | Idée | État | Note |
|---|---|---|---|
| 51 | Profil réseau "Privé" par défaut sur les nouveaux réseaux (au lieu de demander) | `IMPLEMENTABLE` | Registre, mais impact sécurité à documenter clairement si activé |
| 52 | DNS pré-configuré (ex. Cloudflare/Quad9) en option au build | `PLANNED` | Registre interface réseau |
| 53 | Partage de connexion (hotspot) accessible en un clic depuis Quick Settings | `IMPLEMENTABLE` (confirmé natif, 20/12/2026) | Déjà natif Win11, rien à implémenter côté builder. |
| 54 | Mode avion programmable par horaire | `CONCEPT ONLY` | Pas de mécanisme natif de programmation horaire pour ça |
| 55 | Détection réseau lent et bascule auto vers mode "économie de données" | `IMPLEMENTABLE` | Natif Win11 (partiellement), réglage existant |
| 56 | Bluetooth désactivé par défaut (économie batterie) avec réactivation rapide | `IMPLEMENTABLE` | Registre |
| 57 | Partage de fichiers local simplifié (façon AirDrop) entre PC | `PARTIAL` (20/12/2026) | Recadré : "nécessiterait une app" ne voulait pas dire infaisable, juste pas improvisable sans précaution — `apps/local-share/` : vraie app C#/.NET 8 WPF, découverte des pairs par diffusion UDP (annonce de présence uniquement) + transfert par TCP. **Sécurité non négociable** : AUCUN octet de fichier n'est jamais écrit sur le disque sans un clic explicite "Accepter" — le protocole lit d'abord un en-tête (expéditeur/nom/taille), affiche une boîte de dialogue de confirmation, et ne lit la suite du flux réseau qu'après acceptation. `builder/modules/48s-local-share-experimental.sh` compile et dépose l'app + raccourci bureau. **Compilation + dépôt testés de bout en bout avec succès** (PE32+ confirmé). **Fonctionnement réel du protocole entre deux vraies machines `UNCONFIRMED`** — pas de réseau Windows multi-machines testable ici. Flag `local_share_experimental`, désactivé par défaut. |
| 58 | VPN intégré au profil de build (config WireGuard pré-remplie, opt-in) | `PARTIAL` (22/12/2026) | `scripts/first-logon/FirstLogon.ps1` : importe un tunnel (`wireguard.exe /installtunnelservice <conf>`, commande officielle documentée) **seulement si** le client WireGuard est déjà installé ET qu'un fichier `C:\Windows12\vpn\wireguard.conf` existe (fourni par l'utilisateur) — sinon ne fait rien. **N'installe PAS WireGuard automatiquement** : recherché réellement, aucun flag d'installation silencieuse fiable du client lui-même n'est confirmé (une source rapporte que la fenêtre d'installation s'affiche quand même) — pas de valeur devinée. Vérifié par un vrai parse PowerShell 7.4.6 (0 erreur). |
| 59 | Indicateur de qualité Wi-Fi détaillé (dBm) dans la barre des tâches | `CONCEPT ONLY` | Nécessiterait un patch shell, comme la barre pilule |
| 60 | Historique des connexions réseau consultable simplement | `IMPLEMENTABLE` (confirmé natif, 20/12/2026) | Natif via Event Viewer — rien à coder côté builder, pas d'UI dédiée plus simple nativement disponible. |

### 🤖 IA & assistant

| # | Idée | État | Note |
|---|---|---|---|
| 61 | Copilot désactivé par défaut (opt-in explicite) | `IMPLEMENTED` | `builder/modules/47-privacy-performance.sh` : `HKLM\Policies\Microsoft\Windows\WindowsCopilot\TurnOffWindowsCopilot`=1. Écrit + relu avec succès. **Complément (26/09/2026, demande explicite de l'utilisateur "juste réactiver/exposer Copilot proprement")** : `apps/taskbar/Pills/DockPill.cs` ajoute un bouton Copilot dans le dock de la barre flottante maison, qui lance le VRAI Copilot Windows natif via son URI officiel (`ms-copilot:`) — pas une réimplémentation. Reste soumis à la policy `TurnOffWindowsCopilot` ci-dessus : sur un build avec `privacy_performance` actif (profil par défaut), ce bouton ne lance rien tant que l'utilisateur n'a pas retiré la policy lui-même — volontairement pas de contournement automatique depuis l'app. Compilation vérifiée (voir #6 pour le détail de la méthode de vérification de `apps/taskbar`), rendu visuel réel `UNCONFIRMED` même limite que le reste de la barre. |
| 62 | Assistant vocal local léger (alternative offline à Copilot) | `CONCEPT ONLY` | Développement d'app IA complet, hors périmètre de ce projet de customisation ISO |
| 63 | Résumé auto des notifications manquées (façon "digest") | `CONCEPT ONLY` | Nécessiterait une app tierce avec accès notifications |
| 64 | Recherche Windows augmentée par IA locale (recherche sémantique fichiers) | `CONCEPT ONLY` | Hors périmètre, projet de customisation pas de moteur IA |
| 65 | Raccourci "Assistant" configurable (ouvre l'app IA de son choix) | `PARTIAL` (21/12/2026) | `builder/modules/48v-assistant-shortcut-experimental.sh` : clé `HKCU\Software\Windows12\AssistantPath` (profil Default, pointe par défaut vers `C:\Windows12\cortana\Cortana.exe`) + raccourci bureau `Assistant Windows 12.bat` qui lit cette clé et lance l'exécutable désigné — "configurable" = changer la valeur de la clé pour pointer vers n'importe quelle autre app. **Écrit ET relu avec succès sur un vrai `NTUSER.DAT`** extrait de l'ISO officielle. Flag `assistant_shortcut_experimental`, désactivé par défaut. Rendu réel au boot `UNCONFIRMED`. |

### 🎵 Multimédia

| # | Idée | État | Note |
|---|---|---|---|
| 66 | Lecteur multimédia natif re-thémé (accent) | `PARTIAL` | Le lecteur Windows Media Player natif hérite déjà de l'accent système |
| 67 | Codecs additionnels pré-installés (via provisioning) | `PLANNED` | Provisioning package offline, faisable |
| 68 | Egaliseur audio système accessible depuis Quick Settings | `CONCEPT ONLY` | Pas de mécanisme natif, dépend du pilote audio |
| 69 | Mode "Cinéma" (assombrit l'écran, désactive notifications) en un raccourci | `PARTIAL` (22/12/2026) | `builder/modules/48w-cinema-mode-experimental.sh` : script bascule (`CinemaMode.ps1`) + raccourci bureau — désactive les notifications toast (`HKCU\...\PushNotifications\ToastEnabled`, clé native documentée) et baisse la luminosité à 10% (WMI `WmiMonitorBrightnessMethods`, standard) ; relancer le script restaure l'état précédent. **Scope volontairement réduit** : pas de Focus Assist — son réglage réel est un blob registre non documenté officiellement, même catégorie de risque que `UserPreferencesMask` déjà écartée ailleurs dans ce projet plutôt que deviné. Testé en isolation (dépôt des fichiers confirmé), script vérifié par un vrai parse PowerShell 7.4.6 (0 erreur). **Raccourci clavier ajouté (22/12/2026)** : `scripts/first-logon/FirstLogon.ps1` crée un `.lnk` dans le menu Démarrer avec une propriété `Hotkey = Ctrl+Alt+C` (mécanisme natif Windows documenté — un `.lnk` du menu Démarrer porteur d'un Hotkey est enregistré comme raccourci global, sans app en fond), créé via `WScript.Shell` (COM natif) uniquement si `CinemaMode.ps1` existe. En plus du raccourci bureau `.bat`. Flag `cinema_mode_experimental`, désactivé par défaut. Rendu réel au boot `UNCONFIRMED`. |
| 70 | Windows Spotlight (rotation quotidienne d'images officielles Bing/Windows) sur l'écran de verrouillage activé par défaut | `IMPLEMENTABLE` (déjà natif, rien à faire) | **Vérifié par extraction directe de `NTUSER.DAT` depuis une vraie ISO Windows 11 25H2 stock (20/09/2026)** : `ContentDeliveryManager\RotatingLockScreenEnabled` et `RotatingLockScreenOverlayEnabled` valent **déjà 1 par défaut** sur cette édition/build. Une tentative d'implémentation dans `46-theme.sh` a été écrite puis **retirée** après ce constat — les écrire n'aurait eu aucun effet réel. |
| 71 | Thème sonore complet (démarrage, notifications, erreurs) | `PARTIAL` (22/12/2026) | Complète #90 (démarrage, déjà `IMPLEMENTED`) : `builder/tools/gen_sound_theme.py` synthétise `windows12-{notification,error}.wav` (100% originaux, confirmés non silencieux par analyse des échantillons PCM), `builder/modules/48x-sound-theme-experimental.sh` les active via `AppEvents\Schemes\Apps\.Default\{SystemNotification,SystemExclamation}` (profil Default) — noms d'événements natifs stables depuis Windows 95, même niveau de confiance que `WindowsLogon` déjà utilisé par #90. **Écrit ET relu avec succès sur un vrai `NTUSER.DAT`**. Flag `sound_theme_experimental`, désactivé par défaut. Rendu réel au boot `UNCONFIRMED`. |
| 72 | Capture d'écran améliorée (annotations rapides intégrées) | `IMPLEMENTABLE` (confirmé natif, 20/12/2026) | Déjà natif Win11 (Outil Capture d'écran), rien à implémenter côté builder. |
| 73 | Enregistrement d'écran système avec watermark optionnel | `CONCEPT ONLY` | Nécessiterait modification de l'app Xbox Game Bar, non supporté |
| 74 | Visionneuse de photos par défaut re-thémée | `IMPLEMENTABLE` | Registre associations de fichiers |
| 75 | Radio/webradio intégrée en widget | `PLANNED` | App tierce légère |

### 💽 Installation, maintenance & mises à jour

| # | Idée | État | Note |
|---|---|---|---|
| 76 | `autounattend.xml` (langue/clavier, EULA, sélection d'édition, compte local, écrans OOBE sautés) | `PARTIAL` | `builder/modules/43-autounattend.sh` : fichier déposé à la racine de l'ISO, XML validé bien formé et confirmé présent dans l'ISO générée (20/09/2026). **Comportement réel au boot Windows Setup `UNCONFIRMED`** (jamais testé sur un vrai démarrage dans cet environnement de dev) — ne PAS présenter comme "les écrans sont sautés" tant qu'un test réel n'a pas confirmé. Volontairement PAS de partitionnement automatique (écran disque laissé à l'utilisateur, trop risqué à automatiser à l'aveugle). **Ajout du 12/12/2026** (demande explicite de FuraxDev : "on enlève le TPM / secure boot temporairement pr les tests") : clés `HKLM\SYSTEM\Setup\LabConfig` (`BypassTPMCheck`/`BypassSecureBootCheck`/`BypassRAMCheck`/`BypassStorageCheck`/`BypassCPUCheck`) écrites via `RunSynchronousCommand` (`reg.exe`) dans la passe windowsPE — mécanisme documenté officiellement par Microsoft (support.microsoft.com, méthode registre pour installer Windows 11 sur matériel non supporté), PAS un patch de `setup.exe`. Utile pour tester dans QEMU/VirtualBox sans vTPM configuré, et sans effet négatif sur du matériel qui a déjà TPM 2.0/Secure Boot (le Setup ignore juste des clés devenues inutiles). Ne contourne PAS Secure Boot au niveau firmware réel, juste la vérification de compatibilité du Setup. |
| 77 | Écran de bienvenue post-install "Bienvenue sur Windows 12" | `PARTIAL` | `builder/modules/41-first-logon.sh` : dépose `FirstLogon.ps1` + écrit `HKLM\...\RunOnce\Windows12FirstLogon`. Écriture confirmée (relue dans l'ISO générée). **Affichage réel du message au premier login `UNCONFIRMED`** (pas de boot Windows possible dans cet environnement). |
| 78 | Mises à jour Windows différées de X jours par défaut (stabilité) | `IMPLEMENTED` | `builder/modules/47-privacy-performance.sh` : `HKLM\Policies\Microsoft\Windows\WindowsUpdate\DeferFeatureUpdatesPeriodInDays`=7. Écrit + relu avec succès. |
| 79 | Point de restauration auto créé juste après l'installation | `PARTIAL` | Même mécanisme que #77 : `FirstLogon.ps1` appelle `Checkpoint-Computer` au premier login (RunOnce). Écriture/dépôt confirmés. **Création réelle du point de restauration `UNCONFIRMED`** — dépend aussi de la Restauration système activée/non bloquée par policy sur la machine cible, non testable ici. |
| 80 | Vérification d'intégrité (SFC/DISM) programmée en tâche planifiée mensuelle | `PARTIAL` (20/12/2026) | `scripts/first-logon/FirstLogon.ps1` : enregistre `Windows12-VerifIntegrite` (`Register-ScheduledTask`, même mécanisme que #84) — `DISM /Online /Cleanup-Image /RestoreHealth` puis `sfc /scannow`, en SYSTEM. **Hebdomadaire plutôt que mensuel** (même écart assumé qu'au #84 : `-Monthly` nécessiterait l'API CIM bas niveau). Vérifié par un vrai parse PowerShell 7.4.6 (`[System.Management.Automation.Language.Parser]::ParseFile`, 0 erreur) — pas juste une relecture, **et le mécanisme `Register-ScheduledTask`/`Unregister-ScheduledTask` lui-même confirmé fonctionnel sur un vrai Planificateur de tâches Windows** (job CI `windows-runtime-tests`, 20/12/2026, aller-retour réel). **Création/exécution réelle de CETTE tâche précise (DISM+SFC) au premier login `UNCONFIRMED`**, même limite que #77/#79/#84. |
| 81 | Sauvegarde auto vers un dossier local dès la configuration initiale | `PLANNED` | Configuration "Historique des fichiers" via script |
| 82 | Rollback en un clic depuis un raccourci bureau | `RETIRÉ` (12/12/2026) | Mécanisme retiré du projet à la demande explicite de FuraxDev — plus de module, plus de script, plus de raccourci bureau. La restauration système native de Windows (backlog #79) reste le filet de sécurité. |
| 83 | Rapport de santé système (espace disque, RAM, température) au démarrage | `PARTIAL` (20/12/2026) | Recadré : "nécessiterait une app dédiée" ne veut pas dire infaisable — `apps/health-report/` l'est, une vraie app C#/.NET 8 WPF lisant `DriveInfo`/WMI `Win32_OperatingSystem`/`Win32_Processor`/`MSAcpi_ThermalZoneTemperature` (vraies API, aucune valeur inventée ; température honnêtement affichée "non disponible sur ce matériel" si l'ACPI ne l'expose pas, plutôt que masquée ou devinée). `builder/modules/48q-health-report-experimental.sh` compile et dépose l'app + un raccourci bureau. **Compilation + dépôt testés de bout en bout avec succès** (PE32+ confirmé). Rendu réel sur un Windows démarré `UNCONFIRMED`. Flag `health_report_experimental`, désactivé par défaut. |
| 84 | Nettoyage auto des fichiers temporaires programmé | `PARTIAL` | `scripts/first-logon/FirstLogon.ps1` : enregistre une tâche planifiée `Windows12-NettoyageTemp` via `Register-ScheduledTask` au premier login (`Remove-Item` sur le TEMP utilisateur + `Windows\Temp`, exécutée en tant que SYSTEM). Le backlog envisageait une fréquence mensuelle ; **hebdomadaire** a été choisi à la place (`New-ScheduledTaskTrigger` n'expose pas `-Monthly` sans passer par l'API CIM bas niveau, plus fragile à écrire sans pouvoir tester sur un vrai Windows démarré) — écart assumé et documenté dans le script. Dépôt du script + présence du bloc confirmés par extraction directe du WIM généré (22/09/2026). **Exécution réelle (la tâche se crée-t-elle vraiment au premier login ?) `UNCONFIRMED`**, même limite que #77/#79 (pas de boot Windows possible dans cet environnement de dev). |
| 85 | Mode "installation silencieuse" complet sans interaction (entreprise) | `PLANNED` | `autounattend.xml` poussé à fond, cas d'usage différent du profil grand public |

### 🎨 Personnalisation avancée

| # | Idée | État | Note |
|---|---|---|---|
| 86 | Galerie de wallpapers (plusieurs variantes, pas qu'une seule) | `IMPLEMENTED` (déjà fait, confirmé 20/12/2026) | `assets/wallpapers/` contient déjà 4 fonds (1 tiers + 3 générés), sélectionnables via la grille 2×2 d'`apps/oobe-welcome/Screens/Personalize.cs` ET d'`apps/settings` (toujours accessible, pas que lors du premier login) — pas une simple liste d'assets inertes, une vraie UI de sélection déjà écrite et fonctionnelle (mécanisme). |
| 87 | Curseurs de souris custom (pack assorti au thème) | `PARTIAL` (20/12/2026) | Rôle "Arrow" seul, voir section dédiée ci-dessus. **`furax-arrow.cur` confirmé chargeable par le vrai `LoadImage()` de `user32.dll`** (job CI `windows-runtime-tests`, 20/12/2026, P/Invoke réel sur `windows-latest`) — le fichier est un `.cur` valide pour Windows, pas juste pour Pillow. Les autres rôles (Main/Hand, I-beam, Attente...) restent `PLANNED`, faute d'avoir pu isoler leur forme dans la vidéo. |
| 88 | Icônes système custom (dossiers, corbeille, ce PC) | `IMPLEMENTED` (20/12/2026) | `builder/tools/gen_icons.py` génère 5 icônes 100% originales (formes géométriques en dégradé, mêmes couleurs que le reste du projet), `builder/modules/48n-custom-icons-experimental.sh` les dépose (`C:\Windows12\icons\`) et les active via `Explorer\CLSID\{GUID}\DefaultIcon` (Corbeille vide/pleine, Ce PC, Fichiers utilisateur, Réseau) — mécanisme natif, identique au réglage "Personnaliser les icônes du Bureau" des Paramètres. **Écrit ET relu avec succès sur un vrai `NTUSER.DAT`** extrait de l'ISO officielle, fichiers .ico confirmés valides (`file`, 4 résolutions 16/32/48/256px) et rendu visuel vérifié (aperçu composé). Ne couvre PAS l'icône générique des dossiers ordinaires (nécessiterait un `desktop.ini` par dossier ou un patch de `shell32.dll`, hors de portée). Flag `custom_icons_experimental`, désactivé par défaut. **Les 5 fichiers `.ico` confirmés chargeables par le vrai `LoadImage()` de `user32.dll`** (job CI `windows-runtime-tests`, 20/12/2026). Rendu réel au boot (l'affectation effective via `DefaultIcon` dans l'Explorateur) `UNCONFIRMED`. |
| 89 | Police système alternative (si lisibilité confirmée) | `IMPLEMENTED` (déjà fait, confirmé 20/12/2026) | Risque de casse UI évité par un **choix opt-in**, pas un remplacement forcé par défaut : `builder/modules/48h-font-family-experimental.sh` dépose Inter/Manrope (polices réelles, rendu vérifié) mais n'écrit PAS la clé de substitution automatiquement ; `apps/oobe-welcome/Screens/Personalize.cs` (combo "Police d'écriture") et `apps/settings` l'exposent comme choix explicite de l'utilisateur, qui appelle `NativeMethods.SetSystemFontSubstitute` → `HKCU\Software\Microsoft\Windows NT\CurrentVersion\FontSubstitutes\"Segoe UI"` (clé HKCU, réversible, n'affecte que l'utilisateur courant). "Segoe UI (par défaut)" supprime la valeur plutôt que d'en écrire une. |
| 90 | Sons de démarrage custom | `IMPLEMENTED` (20/12/2026) | `builder/tools/gen_startup_sound.py` : chime 100% original synthétisé (arpège montant Mi majeur, 2.2s, confirmé non silencieux — amplitude max 11171/32767 vérifiée par analyse réelle des échantillons PCM). `builder/modules/48o-startup-sound-experimental.sh` le dépose (`C:\Windows12\sounds\`) et l'active via `HKCU\AppEvents\Schemes\Apps\.Default\WindowsLogon\.Current` (profil Default) + force l'activation via `HKLM\...\Policies\System\DisableStartupSound`=0 (clé confirmée par plusieurs sources communautaires concordantes). **Écrit ET relu avec succès sur de vraies ruches SOFTWARE + NTUSER.DAT** extraites de l'ISO officielle, **et le fichier `.wav` lui-même confirmé lisible par le vrai sous-système audio Windows** (`System.Media.SoundPlayer.Load()`, job CI `windows-runtime-tests`, 20/12/2026). Flag `startup_sound_experimental`, désactivé par défaut. Rendu réel au boot (le son joué au logon) `UNCONFIRMED`. |
| 91 | Écran de veille custom (vagues animées) | `PARTIAL` (20/12/2026) | `apps/screensaver/` : app C#/.NET 8 WPF, vagues animées en dégradé Bleu nuit/Violet/Magenta (mêmes teintes que le reste du projet), gère les 3 arguments standard d'un `.scr` (`/s` plein écran avec fermeture sur mouvement souris/touche, `/p` intégration dans la mini-fenêtre d'aperçu du Panneau de configuration via `SetParent`/`MoveWindow`, `/c` message de configuration). `builder/modules/48p-screensaver-experimental.sh` compile l'app (`dotnet publish`), dépose l'exe renommé `.scr` et active `Control Panel\Desktop\SCRNSAVE.EXE` + `ScreenSaveActive`/`ScreenSaveTimeOut` (profil Default). **Compilation + dépôt + écriture registre testés de bout en bout avec succès** (PE32+ confirmé via `file`, clés écrites ET relues sur un vrai `NTUSER.DAT`), **et l'exe lui-même lancé en mode `/s` sur un vrai Windows sans planter dans les 4 premières secondes** (job CI `windows-runtime-tests`, 20/12/2026, runner `windows-latest`) — un vrai test d'exécution, pas qu'une compilation. **Fonctionnement visuel réel (rendu des vagues, bascule `/p`/`/c`) sur une session Windows interactive complète reste `UNCONFIRMED`** — un runner CI headless ne permet pas de vérifier le rendu graphique lui-même. Flag `screensaver_experimental`, désactivé par défaut. |
| 92 | Thème clair alternatif (pas que sombre) avec la même identité visuelle | `IMPLEMENTED` | `builder/modules/46-theme.sh` accepte maintenant `$THEME_VARIANT` (dark/light) lu depuis le profil (`theme_variant:` dans le YAML). Nouveau profil `builder/profiles/light.yaml`. Transparence/accent/icônes centrées identiques dans les deux variantes. Vérifié : build réel avec `--profile light`, `AppsUseLightTheme`/`SystemUsesLightTheme` relus = 1 dans l'ISO générée ; non-régression confirmée avec `--profile minimal` (dark) sur le même run = 0. |
| 93 | Fonds d'écran adaptatifs (différents par heure de la journée) | `IMPLEMENTABLE` | Natif Win11 ("Windows Spotlight" ou diaporama programmé) |
| 94 | Pack de thème complet exportable/partageable (`.deskthemepack`) | `PARTIAL` (20/12/2026) | `assets/theme/Windows12.theme` : vrai fichier `.theme` natif Windows (fond d'écran, accent, curseur `furax-arrow.cur`, son de démarrage — tous déjà réels ailleurs dans ce projet), installable en double-clic et partageable tel quel. `builder/modules/48r-theme-pack-experimental.sh` le dépose dans le profil Default (apparaît dans Paramètres > Personnalisation > Thèmes) + une copie exportable sur le Bureau public. Testé en isolation. **PAS de vrai `.deskthemepack`** (conteneur Cabinet autour du `.theme`) : aucun outil de création Cabinet disponible dans cet environnement Linux (`lcab` absent) — plutôt que d'improviser un format non vérifié, livré en `.theme` seul (un format Windows complet et autonome, pas un sous-ensemble dégradé). **Structure du fichier (sections `[Theme]`/`[Control Panel\Desktop]`/`[Control Panel\Colors]`/`[VisualStyles]`) confirmée présente par relecture directe sur un vrai Windows** (job CI `windows-runtime-tests`, 20/12/2026) — pas encore un test d'application réelle du thème via l'UI Windows (`UNCONFIRMED`). Flag `theme_pack_experimental`, désactivé par défaut. |
| 103 | Animation de boot « Windows 12 » (logo + spinner de la vidéo, morphose comprise) | `PARTIAL` (21/12/2026) | `builder/modules/48u-boot-animation-experimental.sh` + `builder/tools/gen_boot_animation_frames.py` (430 frames BMP 176×564 converties depuis `video/frames/boot/`, extraction exacte de la vidéo concept, 60 i/s = 7,2 s) + `assets/boot-animation/hackbgrt/` (HackBGRT animé, fork MIT) + hook `scripts/first-logon/FirstLogon.ps1` (`setup.exe batch install enable-bcdedit`). Rendu réel au boot `UNCONFIRMED` (test VM UEFI jetable, Secure Boot off). Flag `boot_animation_experimental` (activé dans `full-aggressive`) |

### 🧪 Outillage projet (pas des features Windows, mais utiles au dev)

| # | Idée | État | Note |
|---|---|---|---|
| 95 | Profil de build `lite.yaml` optimisé ressources | `IMPLEMENTED` | Ajouté à l'instant, voir `builder/profiles/lite.yaml` |
| 96 | Détection auto de RAM dispo dans `launch-viewer.sh`/`.ps1` (ajuste `--ram` automatiquement) | `IMPLEMENTED` | **Déjà fait dans les deux scripts, doc obsolète corrigée (23/09/2026)** : `vm/launch-viewer.sh` lit `MemAvailable` dans `/proc/meminfo`, `vm/launch-viewer.ps1` lit `Win32_OperatingSystem.FreePhysicalMemory` via CIM — les deux allouent ~50% de la RAM DISPONIBLE (pas totale) à la VM, bornée entre 1024 et 4096 Mo, avec repli sur 2048 Mo si la détection échoue. `--ram`/`-Ram` reste disponible pour forcer une valeur. C'est exactement le garde-fou qui a été ajouté après le premier crash VM par RAM hôte insuffisante (voir historique du projet). |
| 97 | `osh` : mode "batch" pour envoyer plusieurs commandes en une fois (moins de latence Supabase) | `PLANNED` | Amélioration de `tools/openconnect/osh` |
| 98 | Tests automatisés du builder en CI (GitHub Actions) sur une ISO factice | `PARTIAL` | `.github/workflows/ci.yml` (23/09/2026) : valide la SYNTAXE de tout le projet à chaque push/PR (`bash -n` sur tous les `.sh`, `python3 -m py_compile` sur les outils hivex, `xmllint` sur `autounattend.xml`, parse PowerShell via l'API `[System.Management.Automation.Language.Parser]` — sans exécution). Ce n'est PAS le test "ISO factice + pipeline complet" envisagé à l'origine : fabriquer une fausse ISO exploitable par hivex nécessiterait des ruches de registre valides, et il n'existe pas de moyen simple d'en générer une "vide" sans repartir d'une vraie ruche Windows — jugé hors périmètre pour un dépôt/CI public. Vérifié localement avant push, **et confirmé pour de vrai sur GitHub Actions** (23/09/2026) : les deux premiers runs déclenchés par le push (branches `claude/furax-windows-12-beta-721he2` et `x86`) sont passés en `success` (runs #35813551471 et #35813554349, consultés via l'API GitHub Actions) — ce module est le premier de tout le projet dont l'exécution réelle a pu être vérifiée en dehors de cet environnement de développement, plutôt que seulement par relecture de fichiers. **Ajout du 20/12/2026** (demande explicite FuraxDev : "Github actions :)" — un runner Windows GitHub Actions est une vraie machine Windows jetable, donc sans risque réel) : nouveau job `windows-runtime-tests` (`runs-on: windows-latest`) qui compile les 8 vraies apps C#/.NET du projet, lance chaque `.exe` GUI et confirme qu'il ne plante pas au démarrage, écrit/relit pour de vrai les clés de registre Auto HDR/presse-papiers cloud/police ajoutées cette session sous `HKCU:`, charge `furax-arrow.cur` et les 5 icônes via le vrai `LoadImage()` de `user32.dll` (P/Invoke), valide `windows12-startup.wav` via `System.Media.SoundPlayer`, fait un aller-retour `Register-ScheduledTask`/`Unregister-ScheduledTask` réel, confirme la présence des cmdlets `Get-Tpm`/`Get-BitLockerVolume`/`Enable-BitLocker`, valide la structure de `Windows12.theme`, résout réellement l'URL de la dernière release PowerToys, et vérifie la présence de `makepri.exe` (SDK Windows) sans jamais toucher à un vrai fichier Microsoft (`SystemSettings.exe` ou autre) — toujours zéro fichier Microsoft committé. YAML validé (`yaml.safe_load`) et chaque bloc PowerShell re-vérifié par le même parseur AST réel que le reste du projet (0 erreur). **Confirmé pour de vrai sur GitHub Actions** (20/12/2026, commit `d16a7c3`, run #50643670287) : `windows-runtime-tests` ET `syntax-check` sont passés en `success` — c'est la première fois que les 8 apps du projet compilent ET s'exécutent sans crash immédiat sur un vrai Windows, que les clés de registre Auto HDR/presse-papiers cloud/police sont acceptées par un vrai moteur de registre Windows, que `furax-arrow.cur` et les 5 icônes sont confirmés chargeables par le vrai `LoadImage()` de `user32.dll`, que `windows12-startup.wav` est confirmé lisible par `System.Media.SoundPlayer`, qu'un aller-retour `Register-ScheduledTask`/`Unregister-ScheduledTask` réel fonctionne, que les cmdlets TPM/BitLocker existent bien sur ce Windows, et que `makepri.exe` (SDK Windows) a été localisé sur le runner. Ne teste PAS un cycle d'installation/OOBE complet (le runner a déjà Windows installé) ni un vrai cycle déconnexion/reconnexion (un reboot casserait le job CI lui-même) — limites documentées explicitement dans le commentaire d'en-tête du job. |
| 99 | Dashboard web de suivi des builds (historique, tailles, features actives) | `PLANNED` | Petit artifact/app séparée, hors périmètre immédiat |
| 100 | Documentation vidéo (screencast) du build de bout en bout | `PLANNED` | Nécessite un boot VM confirmé d'abord (prérequis non encore validé) |
| 101 | Réapplication auto des réglages après une mise à jour Windows (résiste au reset de policies/registre par Windows Update) | `PARTIAL` | Demande explicite de l'utilisateur (FuraxDev, 25/09/2026), suite à la découverte que la fidélité pixel-perfect à la vidéo (barre flottante Windhawk) implique un outil tiers fragile aux mises à jour. `scripts/reapply/Reapply-Windows12.ps1` : miroir live (cmdlets PowerShell, pas hivex) des mêmes clés que les modules 42/45/46/47. `scripts/first-logon/FirstLogon.ps1` enregistre une tâche planifiée persistante `Windows12-Reapply` (déclencheurs AtLogOn + quotidien 4h) qui le rejoue. Vérifié : les scripts déposés dans l'ISO générée sont identiques octet pour octet aux sources locales (extraction directe du WIM, 25/09/2026) ; les fichiers `.ps1` du projet parsent sans erreur avec un vrai interpréteur PowerShell 7.4.6 (téléchargé et installé dans cette session — première fois qu'une vérification de syntaxe PowerShell réelle, pas juste une relecture, a été possible ici). **Ce que ça ne couvre PAS** : l'exécution réelle de la tâche planifiée sur un Windows démarré (`UNCONFIRMED`, même limite que #77/#79/#84), et la logique registre elle-même n'a que la même garantie que les modules 42/45/46/47 dont elle est le miroir — pas de nouvelle vérification au-delà. **Mise à jour 12/12/2026** : le rollback applicatif a été retiré du projet ; cette tâche Reapply n'a donc plus rien à désactiver avant de s'exécuter (c'était son rôle quand le rollback existait). |
| 102 | Écran d'accueil "Windows 12" maison AVANT le vrai Windows Setup | `PARTIAL` | Demande explicite de l'utilisateur (FuraxDev, 26/09/2026) : "l'UI, pas l'exe système" — après avoir clairement refusé de patcher `SetupPlatform.exe` (moteur d'installation Microsoft signé : partitionnement/formatage/application d'image, un bug y détruirait des données, aucun moyen de le tester ici). `apps/setup-wizard/` : app C#/.NET 8 WPF (même approche que la barre des tâches, sans XAML), fenêtre affichée avant `setup.exe`, qui ne partitionne/formate/installe RIEN. Accroche via `Windows\System32\winpeshl.ini` dans `boot.wim` (mécanisme WinPE officiellement documenté par Microsoft, pas un patch de binaire signé — confirmé par inspection directe que `HKLM\SYSTEM\Setup\CmdLine`="winpeshl.exe" sur l'ISO officielle et qu'aucun `winpeshl.ini` n'existe sur le média stock, recherche exhaustive). **Filet de sécurité** : `[LaunchApps]` liste `wpeinit.exe` puis notre app puis `%SYSTEMDRIVE%\sources\setup.exe` en SÉQUENCE — même si notre app plante ou ne s'affiche pas (WinPE manque potentiellement de composants de composition dont WPF dépend, risque assumé), `setup.exe` démarre quand même juste après. Vérifié réellement : build complet avec le flag activé, exe (154 Mio) ET `winpeshl.ini` extraits DIRECTEMENT du `boot.wim` généré, confirmés identiques/corrects (CRLF correct, contenu exact). **Rendu visuel réel au boot et fonctionnement de l'enchaînement `UNCONFIRMED`** — pas de boot Windows possible dans cet environnement de dev, risque explicitement assumé par l'utilisateur. Flag `setup_wizard_experimental`, désactivé par défaut partout. **Étoffement du 17/12/2026** (demande explicite FuraxDev : "Je veux 100% les mêmes étapes / style", confirmé "100% tous les écrans, même en double") : `apps/setup-wizard/Screens/` passe d'un unique bouton "Continuer" à **8 écrans chaînés** reproduisant `docs/VIDEO_ANALYSIS.md` 00:09→01:53 : Langue → Activation → Édition (6 cartes) → Licence (case à cocher) → Type d'installation (Upgrade désactivé/Custom) → Partition (tableau factice) → Progression (checklist 5 étapes avec icônes, animée) → Redémarrer. **Doublon assumé et documenté** : le vrai `setup.exe` qui suit immédiatement redemande réellement toutes ces informations (langue, licence, partition...) — accepté explicitement par l'utilisateur plutôt que de sauter ces écrans pour éviter la redondance. Aucun de ces écrans ne fait réellement ce qu'il affiche (pas de vraie activation, pas de vrai partitionnement, pas de vraie copie de fichiers) — `dotnet build` et `dotnet publish -r win-x64 --self-contained` vérifiés, PE32+ réel confirmé via `file`. Rendu visuel réel `UNCONFIRMED` (même limite que ci-dessus). |
