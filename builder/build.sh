#!/usr/bin/env bash
# build.sh — Windows 12 Beta — pipeline de build (Phase 2 : builder minimal)
#
# Usage:
# ./builder/build.sh --iso <chemin.iso> [--profile minimal|full] [--dry-run]
# [--work-dir <chemin>] [--out <chemin.iso>] [--wim-index N] [--keep-work]
#
# Ce script NE modifie JAMAIS l'ISO source (toujours ouverte en lecture seule).
# Il doit être exécuté en root (montage WIM + édition de registre offline).
set -euo pipefail

BUILDER_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "$BUILDER_DIR/.." && pwd)"

# shellcheck source=lib/common.sh
source "$BUILDER_DIR/lib/common.sh"
for m in "$BUILDER_DIR"/modules/*.sh; do
  # shellcheck disable=SC1090
  source "$m"
done

# --- Valeurs par défaut ---
ISO_PATH=""
PROFILE="minimal"
DRY_RUN=0
WORK_ROOT="$PROJECT_ROOT/build/_work"
OUT_DIR="$PROJECT_ROOT/build/_out"
OUT_ISO=""
WIM_INDEX=""
KEEP_WORK=0
CLEAN_OLD_OUTPUTS=0
EDITIONS=""

usage() {
  cat <<EOF
Windows 12 Beta — builder (Phase 2 : builder minimal)

Usage: $0 --iso <chemin.iso> [options]

Options:
  --iso <chemin> Chemin vers l'ISO Windows 11 source (obligatoire)
  --profile <nom> Profil de fonctionnalités : minimal (défaut) | full
  --wim-index <N> Index de l'image dans install.wim/install.esd (défaut : 1)
  --editions <liste> Liste d'éditions séparées par des virgules (ex: Home,Pro,Enterprise)
                         à personnaliser TOUTES dans la même ISO finale — chaque nom doit
                         correspondre EXACTEMENT à "Windows 11 <Edition>" dans le WIM source
                         (pas de "Home N"/"Pro for Workstations" automatique). Prioritaire
                         sur --wim-index si les deux sont donnés. Voir docs/FEATURES.md
                         pour les éditions qui n'existent pas dans l'ISO officielle
                         (ex. "S", "Famille") et ne peuvent donc pas être résolues ici.
  --work-dir <chemin> Dossier de travail (défaut : $WORK_ROOT)
  --out <chemin> Chemin de l'ISO générée (défaut : $OUT_DIR/Windows12-Beta-x64.iso)
  --keep-work Ne pas supprimer le dossier de travail après un build réussi
  --clean-old-outputs Supprime les anciens ISOs/rapports/logs de build/_out avant de
                         démarrer ce build (backlog #5, évite l'accumulation disque)
  --dry-run N'exécute aucune commande destructive/de montage, affiche le plan
  -h, --help Affiche cette aide
EOF
}

while [[ $# -gt 0 ]]; do
  case "$1" in
    --iso) ISO_PATH="$2"; shift 2 ;;
    --profile) PROFILE="$2"; shift 2 ;;
    --wim-index) WIM_INDEX="$2"; shift 2 ;;
    --editions) EDITIONS="$2"; shift 2 ;;
    --work-dir) WORK_ROOT="$2"; shift 2 ;;
    --out) OUT_ISO="$2"; shift 2 ;;
    --keep-work) KEEP_WORK=1; shift ;;
    --clean-old-outputs) CLEAN_OLD_OUTPUTS=1; shift ;;
    --dry-run) DRY_RUN=1; shift ;;
    -h|--help) usage; exit 0 ;;
    *) echo "Option inconnue : $1" >&2; usage; exit 2 ;;
  esac
done

if [[ -z "$ISO_PATH" ]]; then
  echo "Erreur : --iso <chemin.iso> est obligatoire." >&2
  usage
  exit 2
fi
ISO_PATH="$(readlink -f "$ISO_PATH" 2>/dev/null || echo "$ISO_PATH")"

PROFILE_FILE="$BUILDER_DIR/profiles/${PROFILE}.yaml"
if [[ ! -f "$PROFILE_FILE" ]]; then
  echo "Erreur : profil inconnu '$PROFILE' (fichier attendu : $PROFILE_FILE)" >&2
  exit 2
fi

BUILD_ID="$(date '+%Y%m%d-%H%M%S')"
WORK_DIR="$WORK_ROOT/furax-build-$BUILD_ID"
mkdir -p "$WORK_DIR" "$OUT_DIR"
LOG_FILE="$WORK_DIR/build.log"
REPORT_FILE="$OUT_DIR/rapport-build-$BUILD_ID.txt"
: > "$LOG_FILE"

[[ -z "$OUT_ISO" ]] && OUT_ISO="$OUT_DIR/Windows12-Beta-x64.iso"

BUILD_START_TS="$(_log_ts)"

trap cleanup_on_exit EXIT

log_step "Windows 12 Beta — build $BUILD_ID"
log_info "ISO source : $ISO_PATH"
log_info "Profil : $PROFILE ($PROFILE_FILE)"
log_info "Mode : $([[ "$DRY_RUN" -eq 1 ]] && echo 'DRY-RUN (aucune modification)' || echo 'RÉEL')"
log_info "Dossier travail: $WORK_DIR"
log_info "ISO de sortie : $OUT_ISO"
log_info "Fichier de log : $LOG_FILE"

if [[ "$CLEAN_OLD_OUTPUTS" -eq 1 ]]; then
  log_step "Nettoyage des anciennes sorties (--clean-old-outputs, backlog #5)"
  clean_old_outputs "$OUT_DIR"
fi

# Lecture minimale du profil (le format est volontairement simple en Phase 2 — pas de vraie
# hiérarchie de features à interpréter pour l'instant, voir builder/profiles/*.yaml).
if grep -q '^\s*trivial_marker:\s*true' "$PROFILE_FILE"; then
  FEATURE_TRIVIAL_MARKER=1
else
  FEATURE_TRIVIAL_MARKER=0
fi
if grep -q '^\s*wallpaper:\s*true' "$PROFILE_FILE"; then
  FEATURE_WALLPAPER=1
else
  FEATURE_WALLPAPER=0
fi
if grep -q '^\s*installer_background:\s*true' "$PROFILE_FILE"; then
  FEATURE_INSTALLER_BACKGROUND=1
else
  FEATURE_INSTALLER_BACKGROUND=0
fi
if grep -q '^\s*autounattend:\s*true' "$PROFILE_FILE"; then
  FEATURE_AUTOUNATTEND=1
else
  FEATURE_AUTOUNATTEND=0
fi
if grep -q '^\s*first_logon:\s*true' "$PROFILE_FILE"; then
  FEATURE_FIRST_LOGON=1
else
  FEATURE_FIRST_LOGON=0
fi
if grep -q '^\s*branding:\s*true' "$PROFILE_FILE"; then
  FEATURE_BRANDING=1
else
  FEATURE_BRANDING=0
fi
if grep -q '^\s*theme:\s*true' "$PROFILE_FILE"; then
  FEATURE_THEME=1
else
  FEATURE_THEME=0
fi
THEME_VARIANT=$(grep -oP '^\s*theme_variant:\s*\K\w+' "$PROFILE_FILE" || true)
[[ -z "$THEME_VARIANT" ]] && THEME_VARIANT="dark"
export THEME_VARIANT
if grep -q '^\s*privacy_performance:\s*true' "$PROFILE_FILE"; then
  FEATURE_PRIVACY_PERFORMANCE=1
else
  FEATURE_PRIVACY_PERFORMANCE=0
fi
if grep -q '^\s*taskbar_floating_pill_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_TASKBAR_EXPERIMENTAL=1
else
  FEATURE_TASKBAR_EXPERIMENTAL=0
fi
if grep -q '^\s*setup_wizard_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_SETUP_WIZARD_EXPERIMENTAL=1
else
  FEATURE_SETUP_WIZARD_EXPERIMENTAL=0
fi
if grep -q '^\s*debrand_aggressive:\s*true' "$PROFILE_FILE"; then
  FEATURE_DEBRAND_AGGRESSIVE=1
else
  FEATURE_DEBRAND_AGGRESSIVE=0
fi
if grep -q '^\s*cortana_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_CORTANA_EXPERIMENTAL=1
else
  FEATURE_CORTANA_EXPERIMENTAL=0
fi
if grep -q '^\s*browser_identity_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_BROWSER_IDENTITY_EXPERIMENTAL=1
else
  FEATURE_BROWSER_IDENTITY_EXPERIMENTAL=0
fi
if grep -q '^\s*oobe_welcome_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_OOBE_WELCOME_EXPERIMENTAL=1
else
  FEATURE_OOBE_WELCOME_EXPERIMENTAL=0
fi
if grep -q '^\s*emoji_font_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_EMOJI_FONT_EXPERIMENTAL=1
else
  FEATURE_EMOJI_FONT_EXPERIMENTAL=0
fi
if grep -q '^\s*font_family_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_FONT_FAMILY_EXPERIMENTAL=1
else
  FEATURE_FONT_FAMILY_EXPERIMENTAL=0
fi
if grep -q '^\s*settings_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_SETTINGS_EXPERIMENTAL=1
else
  FEATURE_SETTINGS_EXPERIMENTAL=0
fi
if grep -q '^\s*setup_exe_restyle_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_SETUP_EXE_RESTYLE_EXPERIMENTAL=1
else
  FEATURE_SETUP_EXE_RESTYLE_EXPERIMENTAL=0
fi
if grep -q '^\s*oobe_css_restyle_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_OOBE_CSS_RESTYLE_EXPERIMENTAL=1
else
  FEATURE_OOBE_CSS_RESTYLE_EXPERIMENTAL=0
fi
if grep -q '^\s*custom_cursor_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_CUSTOM_CURSOR_EXPERIMENTAL=1
else
  FEATURE_CUSTOM_CURSOR_EXPERIMENTAL=0
fi
if grep -q '^\s*terminal_theme_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_TERMINAL_THEME_EXPERIMENTAL=1
else
  FEATURE_TERMINAL_THEME_EXPERIMENTAL=0
fi
if grep -q '^\s*custom_icons_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_CUSTOM_ICONS_EXPERIMENTAL=1
else
  FEATURE_CUSTOM_ICONS_EXPERIMENTAL=0
fi
if grep -q '^\s*startup_sound_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_STARTUP_SOUND_EXPERIMENTAL=1
else
  FEATURE_STARTUP_SOUND_EXPERIMENTAL=0
fi
if grep -q '^\s*screensaver_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_SCREENSAVER_EXPERIMENTAL=1
else
  FEATURE_SCREENSAVER_EXPERIMENTAL=0
fi
if grep -q '^\s*health_report_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_HEALTH_REPORT_EXPERIMENTAL=1
else
  FEATURE_HEALTH_REPORT_EXPERIMENTAL=0
fi
if grep -q '^\s*theme_pack_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_THEME_PACK_EXPERIMENTAL=1
else
  FEATURE_THEME_PACK_EXPERIMENTAL=0
fi
if grep -q '^\s*local_share_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_LOCAL_SHARE_EXPERIMENTAL=1
else
  FEATURE_LOCAL_SHARE_EXPERIMENTAL=0
fi
if grep -q '^\s*boot_spinner_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_BOOT_SPINNER_EXPERIMENTAL=1
else
  FEATURE_BOOT_SPINNER_EXPERIMENTAL=0
fi
if grep -q '^\s*boot_animation_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_BOOT_ANIMATION_EXPERIMENTAL=1
else
  FEATURE_BOOT_ANIMATION_EXPERIMENTAL=0
fi
if grep -q '^\s*assistant_shortcut_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_ASSISTANT_SHORTCUT_EXPERIMENTAL=1
else
  FEATURE_ASSISTANT_SHORTCUT_EXPERIMENTAL=0
fi
if grep -q '^\s*cinema_mode_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_CINEMA_MODE_EXPERIMENTAL=1
else
  FEATURE_CINEMA_MODE_EXPERIMENTAL=0
fi
if grep -q '^\s*sound_theme_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_SOUND_THEME_EXPERIMENTAL=1
else
  FEATURE_SOUND_THEME_EXPERIMENTAL=0
fi
if grep -q '^\s*file_manager_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_FILE_MANAGER_EXPERIMENTAL=1
else
  FEATURE_FILE_MANAGER_EXPERIMENTAL=0
fi
if grep -q '^\s*setup_native_experimental:\s*true' "$PROFILE_FILE"; then
  FEATURE_SETUP_NATIVE_EXPERIMENTAL=1
else
  FEATURE_SETUP_NATIVE_EXPERIMENTAL=0
fi
log_info "Feature trivial_marker (profil $PROFILE) : $FEATURE_TRIVIAL_MARKER"
log_info "Feature wallpaper (profil $PROFILE) : $FEATURE_WALLPAPER"
log_info "Feature installer_background (profil $PROFILE) : $FEATURE_INSTALLER_BACKGROUND"
log_info "Feature autounattend (profil $PROFILE) : $FEATURE_AUTOUNATTEND (comportement réel au boot Setup UNCONFIRMED, voir docs/FEATURES.md #76)"
log_info "Feature first_logon (profil $PROFILE) : $FEATURE_FIRST_LOGON (exécution réelle au boot UNCONFIRMED)"
log_info "Feature branding (profil $PROFILE) : $FEATURE_BRANDING"
log_info "Feature theme (profil $PROFILE) : $FEATURE_THEME (variante : $THEME_VARIANT)"
log_info "Feature privacy_performance (profil $PROFILE) : $FEATURE_PRIVACY_PERFORMANCE"
log_info "Feature taskbar_floating_pill_experimental (profil $PROFILE) : $FEATURE_TASKBAR_EXPERIMENTAL (EXPERIMENTAL/UNTESTED — application maison compilée au build, opt-in uniquement)"
log_info "Feature setup_wizard_experimental (profil $PROFILE) : $FEATURE_SETUP_WIZARD_EXPERIMENTAL (EXPERIMENTAL/UNTESTED — écran d'accueil maison avant le vrai Setup, opt-in uniquement)"
log_info "Feature debrand_aggressive (profil $PROFILE) : $FEATURE_DEBRAND_AGGRESSIVE (EXPERIMENTAL — supprime \"Windows 11\" hors registre/boot, signatures invalidées, opt-in uniquement, voir docs/AGGRESSIVE_DEBRANDING_LAB.md)"
log_info "Feature cortana_experimental (profil $PROFILE) : $FEATURE_CORTANA_EXPERIMENTAL (EXPERIMENTAL — assistant local type Cortana, actions exécutables uniquement après confirmation explicite, aucun modèle .gguf fourni, opt-in uniquement)"
log_info "Feature browser_identity_experimental (profil $PROFILE) : $FEATURE_BROWSER_IDENTITY_EXPERIMENTAL (EXPERIMENTAL — extension User-Agent/Client Hints 'Windows 12', logique testée réellement sous Chromium, installation manuelle, opt-in uniquement)"
log_info "Feature oobe_welcome_experimental (profil $PROFILE) : $FEATURE_OOBE_WELCOME_EXPERIMENTAL (EXPERIMENTAL — notre propre écran de premier login à la place du vrai OOBE Windows, jamais un patch du composant système, opt-in uniquement, nécessite aussi first_logon actif)"
log_info "Feature emoji_font_experimental (profil $PROFILE) : $FEATURE_EMOJI_FONT_EXPERIMENTAL (EXPERIMENTAL — remplace la police d'emojis par Noto Color Emoji, Google, OFL 1.1, opt-in uniquement)"
log_info "Feature font_family_experimental (profil $PROFILE) : $FEATURE_FONT_FAMILY_EXPERIMENTAL (EXPERIMENTAL — dépose Inter/Manrope (Google Fonts, OFL 1.1), substitution laissée au choix de l'utilisateur via l'écran Personalize, opt-in uniquement)"
log_info "Feature settings_experimental (profil $PROFILE) : $FEATURE_SETTINGS_EXPERIMENTAL (EXPERIMENTAL — notre propre panneau de réglages 'Furax Settings' restylé, jamais un patch du vrai SystemSettings.exe, opt-in uniquement)"
log_info "Feature setup_exe_restyle_experimental (profil $PROFILE) : $FEATURE_SETUP_EXE_RESTYLE_EXPERIMENTAL (EXPERIMENTAL — restyle de sources/setup.exe + sources/fr-FR/Setup.exe.mui, longueur UTF-16 préservée, signature setup.exe invalidée (assumé), rendu réel au boot UNCONFIRMED, opt-in uniquement)"
log_info "Feature oobe_css_restyle_experimental (profil $PROFILE) : $FEATURE_OOBE_CSS_RESTYLE_EXPERIMENTAL (EXPERIMENTAL — RISQUE LE PLUS ÉLEVÉ DU PROJET — restyle CSS du vrai OOBE système (CloudExperienceHost), AppxBlockMap/signature de ce paquet désormais incohérents (impossible à corriger sans clé privée Microsoft), conséquence au boot réellement INCONNUE, opt-in uniquement, à tester sur VM jetable seulement)"
log_info "Feature terminal_theme_experimental (profil $PROFILE) : $FEATURE_TERMINAL_THEME_EXPERIMENTAL (EXPERIMENTAL — thème Windows Terminal (couleurs/police), rendu réel UNCONFIRMED (ACL AppContainer non recréées par un dépôt manuel), opt-in uniquement)"
log_info "Feature custom_icons_experimental (profil $PROFILE) : $FEATURE_CUSTOM_ICONS_EXPERIMENTAL (EXPERIMENTAL — 5 icônes système procédurales (Corbeille/Ce PC/Fichiers/Réseau), mécanisme natif Explorer\\CLSID\\DefaultIcon, opt-in uniquement)"
log_info "Feature startup_sound_experimental (profil $PROFILE) : $FEATURE_STARTUP_SOUND_EXPERIMENTAL (EXPERIMENTAL — son de démarrage synthétisé, mécanisme natif de thème sonore + policy DisableStartupSound, opt-in uniquement)"
log_info "Feature screensaver_experimental (profil $PROFILE) : $FEATURE_SCREENSAVER_EXPERIMENTAL (EXPERIMENTAL — écran de veille .scr compilé (vagues animées), mécanisme natif SCRNSAVE.EXE, opt-in uniquement)"
log_info "Feature health_report_experimental (profil $PROFILE) : $FEATURE_HEALTH_REPORT_EXPERIMENTAL (EXPERIMENTAL — app rapport de santé système (disque/RAM/CPU/température via WMI), opt-in uniquement)"
log_info "Feature theme_pack_experimental (profil $PROFILE) : $FEATURE_THEME_PACK_EXPERIMENTAL (EXPERIMENTAL — pack de thème .theme natif exportable, pas de .deskthemepack (outil Cabinet indisponible), opt-in uniquement)"
log_info "Feature local_share_experimental (profil $PROFILE) : $FEATURE_LOCAL_SHARE_EXPERIMENTAL (EXPERIMENTAL — partage de fichiers local façon AirDrop, AUCUNE écriture sans consentement explicite, protocole réseau réel UNCONFIRMED, opt-in uniquement)"
log_info "Feature custom_cursor_experimental (profil $PROFILE) : $FEATURE_CUSTOM_CURSOR_EXPERIMENTAL (EXPERIMENTAL — curseur flèche reconstruit pixel par pixel depuis Windows_12.1.mp4, mécanisme natif Control Panel\\Cursors, seul le rôle Arrow est remplacé, opt-in uniquement)"
log_info "Feature boot_spinner_experimental (profil $PROFILE) : $FEATURE_BOOT_SPINNER_EXPERIMENTAL (EXPERIMENTAL — redessine les 241 glyphes de l'animation de boot (police Segoe Boot Semilight, patchée au build sur le WIM de l'utilisateur, jamais un fichier Microsoft committé), rendu réel au boot UNCONFIRMED, opt-in uniquement)"
log_info "Feature boot_animation_experimental (profil $PROFILE) : $FEATURE_BOOT_ANIMATION_EXPERIMENTAL (EXPERIMENTAL — animation de boot Windows 12 (logo + spinner de la vidéo), convertie en 430 frames BMP (176×564, 60 i/s, 7,2 s) et posée avec HackBGRT animé (MIT), installation au 1er login, rendu réel au boot UNCONFIRMED, opt-in uniquement)"
log_info "Feature assistant_shortcut_experimental (profil $PROFILE) : $FEATURE_ASSISTANT_SHORTCUT_EXPERIMENTAL (EXPERIMENTAL — raccourci bureau + clé HKCU\\Software\\Windows12\\AssistantPath configurable (pointe vers Cortana locale par défaut), opt-in uniquement)"
log_info "Feature cinema_mode_experimental (profil $PROFILE) : $FEATURE_CINEMA_MODE_EXPERIMENTAL (EXPERIMENTAL — bascule notifications toast + luminosité via un raccourci, PAS de Focus Assist (format registre non documenté, risque écarté), opt-in uniquement)"
log_info "Feature sound_theme_experimental (profil $PROFILE) : $FEATURE_SOUND_THEME_EXPERIMENTAL (EXPERIMENTAL — sons de notification/erreur synthétisés, complète le son de démarrage (#90), mécanisme natif AppEvents\\Schemes, opt-in uniquement)"
log_info "Feature file_manager_experimental (profil $PROFILE) : $FEATURE_FILE_MANAGER_EXPERIMENTAL (EXPERIMENTAL — File explorer Windows 12 maison (acrylic + vraies icônes shell au runtime), app séparée jamais un remplacement d'explorer.exe, opt-in uniquement)"
log_info "Feature setup_native_experimental (profil $PROFILE) : $FEATURE_SETUP_NATIVE_EXPERIMENTAL (EXPERIMENTAL — TRÈS SENSIBLE — remplace le frontend Windows Setup par notre setup natif (Win32+GDI+, winpeshl.ini) qui pilote diskpart/DISM/bcdboot ; EFFACE le disque 0 ; test VM jetable uniquement, opt-in)"
log_info "Feature boot_spinner_experimental (profil $PROFILE) : $FEATURE_BOOT_SPINNER_EXPERIMENTAL (EXPERIMENTAL — redessine les 241 glyphes de l'animation de boot (police Segoe Boot Semilight, patchée au build sur le WIM de l'utilisateur, jamais un fichier Microsoft committé), rendu réel au boot UNCONFIRMED, opt-in uniquement)"

# --- Pipeline ---
module_00_validate
module_10_extract

if [[ "$FEATURE_AUTOUNATTEND" -eq 1 ]]; then
  module_43_autounattend
else
  log_step "43-autounattend : SKIPPED (désactivé par le profil $PROFILE)"
  report_step "43-autounattend" "SKIPPED" "désactivé par le profil"
fi

if [[ "$FEATURE_INSTALLER_BACKGROUND" -eq 1 ]]; then
  module_44_installer_background
else
  log_step "44-installer-background : SKIPPED (désactivé par le profil $PROFILE)"
  report_step "44-installer-background" "SKIPPED" "désactivé par le profil"
fi

if [[ "$FEATURE_SETUP_WIZARD_EXPERIMENTAL" -eq 1 ]]; then
  module_44b_setup_wizard
else
  log_step "44b-setup-wizard : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
  report_step "44b-setup-wizard" "SKIPPED" "expérimental, désactivé par défaut"
fi

# 48z : notre setup natif REMPLACE le frontend Setup (winpeshl.ini) — incompatible avec 44b
# (qui chaîne vers le setup natif). Opère sur boot.wim dans $EXTRACT_DIR (après extraction).
if [[ "$FEATURE_SETUP_NATIVE_EXPERIMENTAL" -eq 1 ]]; then
  if [[ "$FEATURE_SETUP_WIZARD_EXPERIMENTAL" -eq 1 ]]; then
    log_warn "setup_native ET setup_wizard activés : les deux écrivent winpeshl.ini. setup_native (48z) prend le dessus."
  fi
  module_48z_setup_native_experimental
else
  log_step "48z-setup-native : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
  report_step "48z-setup-native" "SKIPPED" "expérimental, désactivé par défaut"
fi

module_20_identify

# customize_one_image : personnalise UNE image (un index WIM = une édition), du montage au
# démontage/commit. Extrait en fonction pour pouvoir être appelée soit une fois (mode
# classique, $WIM_INDEX déjà fixé par --wim-index/défaut), soit en boucle (mode
# --editions, une itération par édition réellement résolue, voir plus bas). Le nom de
# l'édition courante (pour les logs/rapport) est passé en argument ; en mode classique
# c'est juste "$WIN_EDITION_ID" une fois connu après module_20_identify/30_mount.
customize_one_image() {
  local edition_label="${1:-}"
  [[ -n "$edition_label" ]] && log_step ">>> Personnalisation de l'édition : $edition_label (index $WIM_INDEX)"

  module_30_mount

  if [[ "$FEATURE_TRIVIAL_MARKER" -eq 1 ]]; then
    module_40_customize_minimal
  else
    log_step "40-customize-minimal : SKIPPED (désactivé par le profil $PROFILE)"
    report_step "40-customize-minimal" "SKIPPED" "désactivé par le profil"
  fi

  if [[ "$FEATURE_FIRST_LOGON" -eq 1 ]]; then
    module_41_first_logon
  else
    log_step "41-first-logon : SKIPPED (désactivé par le profil $PROFILE)"
    report_step "41-first-logon" "SKIPPED" "désactivé par le profil"
  fi

  if [[ "$FEATURE_BRANDING" -eq 1 ]]; then
    module_42_branding
  else
    log_step "42-branding : SKIPPED (désactivé par le profil $PROFILE)"
    report_step "42-branding" "SKIPPED" "désactivé par le profil"
  fi

  if [[ "$FEATURE_WALLPAPER" -eq 1 ]]; then
    module_45_wallpaper
  else
    log_step "45-wallpaper : SKIPPED (désactivé par le profil $PROFILE)"
    report_step "45-wallpaper" "SKIPPED" "désactivé par le profil"
  fi

  if [[ "$FEATURE_THEME" -eq 1 ]]; then
    module_46_theme
  else
    log_step "46-theme : SKIPPED (désactivé par le profil $PROFILE)"
    report_step "46-theme" "SKIPPED" "désactivé par le profil"
  fi

  if [[ "$FEATURE_PRIVACY_PERFORMANCE" -eq 1 ]]; then
    module_47_privacy_performance
  else
    log_step "47-privacy-performance : SKIPPED (désactivé par le profil $PROFILE)"
    report_step "47-privacy-performance" "SKIPPED" "désactivé par le profil"
  fi

  if [[ "$FEATURE_TASKBAR_EXPERIMENTAL" -eq 1 ]]; then
    module_48_taskbar_experimental
  else
    log_step "48-taskbar-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48-taskbar-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_DEBRAND_AGGRESSIVE" -eq 1 ]]; then
    module_48c_aggressive_debrand
  else
    log_step "48c-aggressive-debrand : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48c-aggressive-debrand" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_CORTANA_EXPERIMENTAL" -eq 1 ]]; then
    module_48d_cortana_experimental
  else
    log_step "48d-cortana-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48d-cortana-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_BROWSER_IDENTITY_EXPERIMENTAL" -eq 1 ]]; then
    module_48e_browser_identity_experimental
  else
    log_step "48e-browser-identity-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48e-browser-identity-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_OOBE_WELCOME_EXPERIMENTAL" -eq 1 ]]; then
    module_48f_oobe_welcome_experimental
  else
    log_step "48f-oobe-welcome-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48f-oobe-welcome-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_EMOJI_FONT_EXPERIMENTAL" -eq 1 ]]; then
    module_48g_emoji_font_experimental
  else
    log_step "48g-emoji-font-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48g-emoji-font-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_FONT_FAMILY_EXPERIMENTAL" -eq 1 ]]; then
    module_48h_font_family_experimental
  else
    log_step "48h-font-family-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48h-font-family-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_SETTINGS_EXPERIMENTAL" -eq 1 ]]; then
    module_48i_settings_experimental
  else
    log_step "48i-settings-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48i-settings-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_OOBE_CSS_RESTYLE_EXPERIMENTAL" -eq 1 ]]; then
    module_48k_oobe_css_restyle_experimental
  else
    log_step "48k-oobe-css-restyle-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48k-oobe-css-restyle-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_CUSTOM_CURSOR_EXPERIMENTAL" -eq 1 ]]; then
    module_48l_custom_cursor_experimental
  else
    log_step "48l-custom-cursor-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48l-custom-cursor-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_TERMINAL_THEME_EXPERIMENTAL" -eq 1 ]]; then
    module_48m_terminal_theme_experimental
  else
    log_step "48m-terminal-theme-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48m-terminal-theme-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_CUSTOM_ICONS_EXPERIMENTAL" -eq 1 ]]; then
    module_48n_custom_icons_experimental
  else
    log_step "48n-custom-icons-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48n-custom-icons-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_STARTUP_SOUND_EXPERIMENTAL" -eq 1 ]]; then
    module_48o_startup_sound_experimental
  else
    log_step "48o-startup-sound-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48o-startup-sound-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_SCREENSAVER_EXPERIMENTAL" -eq 1 ]]; then
    module_48p_screensaver_experimental
  else
    log_step "48p-screensaver-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48p-screensaver-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_HEALTH_REPORT_EXPERIMENTAL" -eq 1 ]]; then
    module_48q_health_report_experimental
  else
    log_step "48q-health-report-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48q-health-report-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_THEME_PACK_EXPERIMENTAL" -eq 1 ]]; then
    module_48r_theme_pack_experimental
  else
    log_step "48r-theme-pack-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48r-theme-pack-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_LOCAL_SHARE_EXPERIMENTAL" -eq 1 ]]; then
    module_48s_local_share_experimental
  else
    log_step "48s-local-share-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48s-local-share-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_BOOT_SPINNER_EXPERIMENTAL" -eq 1 ]]; then
    module_48t_boot_spinner_experimental
  else
    log_step "48t-boot-spinner-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48t-boot-spinner-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_BOOT_ANIMATION_EXPERIMENTAL" -eq 1 ]]; then
    module_48u_boot_animation_experimental
  else
    log_step "48u-boot-animation-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48u-boot-animation-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_ASSISTANT_SHORTCUT_EXPERIMENTAL" -eq 1 ]]; then
    module_48v_assistant_shortcut_experimental
  else
    log_step "48v-assistant-shortcut-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48v-assistant-shortcut-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_CINEMA_MODE_EXPERIMENTAL" -eq 1 ]]; then
    module_48w_cinema_mode_experimental
  else
    log_step "48w-cinema-mode-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48w-cinema-mode-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_SOUND_THEME_EXPERIMENTAL" -eq 1 ]]; then
    module_48x_sound_theme_experimental
  else
    log_step "48x-sound-theme-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48x-sound-theme-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  if [[ "$FEATURE_FILE_MANAGER_EXPERIMENTAL" -eq 1 ]]; then
    module_48y_file_manager_experimental
  else
    log_step "48y-file-manager-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48y-file-manager-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi

  module_50_unmount

  if [[ "$FEATURE_SETUP_EXE_RESTYLE_EXPERIMENTAL" -eq 1 ]]; then
    module_48j_setup_exe_restyle_experimental
  else
    log_step "48j-setup-exe-restyle-experimental : SKIPPED (EXPERIMENTAL, désactivé par défaut/par le profil $PROFILE)"
    report_step "48j-setup-exe-restyle-experimental" "SKIPPED" "expérimental, désactivé par défaut"
  fi
}

if [[ -n "$EDITIONS" ]]; then
  log_step "Mode multi-éditions : résolution des index réels pour « $EDITIONS »"
  IFS=',' read -ra _requested_editions <<< "$EDITIONS"
  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) résoudrait les éditions suivantes dans $WIM_PATH : ${_requested_editions[*]}"
    for _ed in "${_requested_editions[@]}"; do
      WIM_INDEX=1
      customize_one_image "$_ed (dry-run)"
    done
  else
    _resolution=$("${HIVEX_PYTHON:-/usr/bin/python3.12}" "$BUILDER_DIR/tools/resolve_wim_indices.py" "$WIM_PATH" "${_requested_editions[@]}" 2>&1) \
      || { log_error "Résolution des éditions échouée :"$'\n'"$_resolution"; report_step "editions-resolve" "FAILED"; exit 1; }
    log_info "Éditions résolues :"
    echo "$_resolution" | tee -a "$LOG_FILE"
    BUILT_EDITIONS=()
    while IFS='=' read -r _edition_name _edition_index; do
      [[ -z "$_edition_name" ]] && continue
      WIM_INDEX="$_edition_index"
      customize_one_image "$_edition_name"
      BUILT_EDITIONS+=("$_edition_name (index $_edition_index)")
    done <<< "$_resolution"
    log_info "Éditions effectivement personnalisées dans cette ISO : ${BUILT_EDITIONS[*]}"
    report_step "editions-resolve" "OK" "${BUILT_EDITIONS[*]}"
  fi
else
  customize_one_image "${WIN_EDITION_ID:-}"
fi

# Nettoyage des répertoires de staging FUSE orphelins laissés par wimlib-imagex après un
# "unmount --commit" (ex. install.wim.stagingXXXXXXXX à côté de install.wim). Bug réel
# rencontré le 11/12/2026 : ce répertoire existe encore au moment où xorriso scanne
# l'arborescence, mais ses fichiers temporaires ont déjà disparu quand xorriso essaie
# réellement de les LIRE un peu plus tard (nettoyage asynchrone côté wimlib/OS après le
# commit) — des milliers de "file does not exist" (comblés par des zéros) corrompent
# l'ISO finale et la font gonfler. Ces répertoires ne font jamais partie de l'image
# Windows réelle, donc on les supprime explicitement avant d'assembler l'ISO.
if [[ "${DRY_RUN:-0}" -eq 0 && -n "${EXTRACT_DIR:-}" ]]; then
  shopt -s nullglob
  _stale_staging=("$EXTRACT_DIR"/sources/*.staging*)
  shopt -u nullglob
  if [[ ${#_stale_staging[@]} -gt 0 ]]; then
    log_warn "Nettoyage de ${#_stale_staging[@]} répertoire(s) de staging wimlib orphelin(s) avant 60-build-iso : ${_stale_staging[*]}"
    rm -rf "${_stale_staging[@]}"
  fi
  sync
fi

# Deuxième vérification d'espace disque juste avant l'étape la plus lourde (écriture de
# l'ISO finale, ~= taille de l'ISO source). La vérification du module 00 porte sur l'espace
# disponible AU DÉBUT du build — insuffisant si des étapes intermédiaires (ex. 48c, qui
# traite des centaines de fichiers en place) ont fait varier l'usage disque entre-temps
# (constaté réellement le 03/10/2026 : échec xorriso par manque d'espace malgré une
# vérification initiale qui semblait large). On re-vérifie ici avec la taille réelle de
# l'ISO source déjà connue (ISO_SHA256/ISO_PATH disponibles depuis le module 00).
if [[ "${DRY_RUN:-0}" -eq 0 ]]; then
  _iso_size_for_check=$(stat -c '%s' "$ISO_PATH")
  log_info "Vérification d'espace disque avant 60-build-iso (besoin estimé : ~1x taille ISO source + marge)..."
  check_disk_space "$(dirname "$OUT_ISO")" "$(( _iso_size_for_check * 11 / 10 ))" \
    || { log_error "Espace disque insuffisant pour générer l'ISO finale — build interrompu avant d'essayer (plutôt qu'un échec xorriso à mi-écriture)."; exit 1; }
fi

module_60_build_iso

if [[ -n "$EDITIONS" ]]; then
  log_warn "Mode multi-éditions : 70-validate-output ne vérifie le marqueur QUE dans la DERNIÈRE édition personnalisée ($WIM_INDEX) — pas dans chacune. Les autres éditions ont bien été personnalisées (voir le rapport ci-dessus pour chaque édition), simplement pas re-vérifiées individuellement par ce module."
fi
module_70_validate_output

# Nettoyage auto de l'arborescence extraite (évite l'accumulation disque entre builds).
# APRÈS le module 70 (pas avant) : celui-ci lit encore $WIM_PATH (= $EXTRACT_DIR/sources/
# install.wim) pour vérifier la présence du marqueur DANS l'image — le supprimer plus tôt
# désactiverait silencieusement cette vérification.
# Respecte --keep-work (inspection post-build) et ne s'applique qu'en mode réel.
if [[ "${DRY_RUN:-0}" -eq 0 && "${KEEP_WORK:-0}" -eq 0 && -n "${EXTRACT_DIR:-}" && -d "${EXTRACT_DIR:-}" ]]; then
  log_info "Nettoyage de l'arborescence extraite ($EXTRACT_DIR), désormais inutile (contenu dans $OUT_ISO)..."
  rm -rf "$EXTRACT_DIR"
fi

log_step "Build terminé avec succès : $OUT_ISO"
report_step "BUILD" "OK" "$OUT_ISO"
[[ "$DRY_RUN" -eq 0 && "$KEEP_WORK" -eq 0 ]] && log_info "Le dossier de travail sera nettoyé automatiquement (utilise --keep-work pour le conserver) : $WORK_DIR"

exit 0
