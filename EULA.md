# Conditions d'utilisation — Windows 12 Beta (By FuraxDev)

Ce document complète `LICENSE` (qui couvre uniquement le code de ce dépôt). Il précise ce
que ce projet EST et N'EST PAS, pour éviter toute confusion — y compris si ce dépôt devient
public.

## 1. Aucune affiliation avec Microsoft

Ce projet n'est **ni créé, ni approuvé, ni sponsorisé, ni affilié de quelque façon que ce
soit avec Microsoft Corporation**. "Windows" est une marque déposée de Microsoft
Corporation. "Windows 12" / "Windows 12 Beta" utilisé ici est un nom de projet fan-made
("fan-made"), inspiré d'une vidéo concept non officielle, **pas un produit ou une marque
officielle Microsoft**. Toute ressemblance avec un nom de produit réel ou futur de
Microsoft est purement fortuite.

## 2. Ce dépôt ne contient AUCUN fichier Microsoft

Ce dépôt contient uniquement :
- des scripts de build (Bash/Python) qui **modifient une image Windows 11 que tu fournis
  toi-même**,
- des applications tierces originales (C#/.NET) écrites pour ce projet,
- de la documentation,
- quelques polices/assets sous licence libre explicitement créditée (voir
  `assets/fonts/*-LICENSE.txt` et `assets/wallpapers/CREDITS.md`).

**Aucun fichier Windows (ISO, WIM, DLL, exécutable système Microsoft) n'est inclus,
hébergé, ou distribué par ce dépôt.** Pour utiliser ces scripts, tu dois fournir ta propre
image ISO Windows 11 **légalement obtenue et licenciée** (ex. téléchargée directement
depuis les serveurs officiels Microsoft).

## 3. L'ISO générée reste soumise à la licence Microsoft — ne la redistribue pas

Le résultat du build (l'ISO personnalisée) contient le vrai code de Windows 11, protégé par
le droit d'auteur de Microsoft et son propre contrat de licence (EULA Windows). **Générer
une ISO personnalisée ne te donne aucun droit supplémentaire de redistribution** : l'EULA
Windows s'applique toujours intégralement au résultat.

En conséquence :
- Tu es seul responsable du respect de l'EULA Windows pour toute image que tu génères.
- **Ne publie jamais l'ISO générée** (dépôt public, release GitHub, partage de fichier,
  torrent, etc.) — ce serait une redistribution de contenu Microsoft sous copyright, qu'un
  avertissement "fan-made, pas affilié à Microsoft" ne rend PAS légal (un disclaimer protège
  contre la confusion de marque, pas contre une infraction au droit d'auteur).
- Un usage strictement personnel (tu génères, tu installes sur TES machines) est l'usage
  prévu par ce projet.

## 4. Aucune garantie

Ce projet est fourni "tel quel", sans garantie d'aucune sorte. Certaines fonctionnalités
sont marquées `EXPERIMENTAL`, `UNCONFIRMED` ou `PARTIAL` dans `docs/FEATURES.md` — ce
système de statuts existe précisément pour que tu saches ce qui est réellement vérifié
avant de l'utiliser sur une machine à laquelle tu tiens. Aucune fonctionnalité ne modifie le
moteur d'installation Windows signé (`setup.exe`, `oobe.exe`), le panneau de réglages
système (`SystemSettings.exe`) ni la chaîne de boot (`bootmgr`/`winload`/`BCD`/`EFI`) — ce
projet s'interdit explicitement de patcher ces composants, quel que soit le volume de tests
proposé, faute de pouvoir les vérifier de façon fiable.

## 5. Marques tierces

Les noms de produits/marques tiers mentionnés dans ce projet (Windows, Microsoft, Cortana,
Google Fonts, etc.) appartiennent à leurs propriétaires respectifs et sont cités à titre
strictement descriptif/informatif, sans intention de suggérer un partenariat ou une
approbation.
