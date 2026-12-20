#!/usr/bin/env bash
# 48n-custom-icons-experimental.sh — dépose 5 icônes procédurales "Windows 12" (mêmes
# couleurs que partout ailleurs dans le projet : Bleu nuit/Violet/Magenta/Turquoise) et
# les active via le mécanisme natif `Explorer\CLSID\{GUID}\DefaultIcon` — exactement le
# même réglage que "Personnaliser les icônes du Bureau" dans les Paramètres Windows,
# aucun patch de shell32.dll ni de binaire signé.
#
# Backlog docs/FEATURES.md #88 : "Icônes système custom (dossiers, corbeille, ce PC)".
# Portée : les 5 icônes spéciales du Bureau pilotables par CLSID (Corbeille vide/pleine,
# Ce PC, Fichiers utilisateur, Réseau). PAS l'icône générique des dossiers ordinaires :
# changer ÇA nécessiterait soit un `desktop.ini` par dossier (pas un réglage global),
# soit un patch de `shell32.dll` (refusé, même catégorie que les autres binaires signés)
# — honnêtement hors de portée de ce module, laissé `PLANNED`.
#
# Icônes générées par builder/tools/gen_icons.py (Pillow, formes géométriques simples en
# dégradé, 100% original) — voir ce script pour la méthode. Déposées dans
# C:\Windows12\icons\ (même convention que les autres assets du projet).

module_48n_custom_icons_experimental() {
  log_step "48n-custom-icons-experimental : icônes système Windows 12 (EXPERIMENTAL)"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) déposerait 5 .ico dans \$MOUNT_DIR/Windows12/icons et écrirait les clés Explorer\\CLSID\\{...}\\DefaultIcon"
    report_step "48n-custom-icons-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "${MOUNT_DIR:-}" ]]; then
    log_warn "\$MOUNT_DIR introuvable — étape SKIPPED."
    report_step "48n-custom-icons-experimental" "SKIPPED" "MOUNT_DIR absent"
    return 0
  fi

  local icons_src_dir="$PROJECT_ROOT/assets/icons"
  local icon_files=("recycle-bin-empty.ico" "recycle-bin-full.ico" "this-pc.ico" "user-files.ico" "network.ico")
  for f in "${icon_files[@]}"; do
    if [[ ! -f "$icons_src_dir/$f" ]]; then
      log_warn "assets/icons/$f introuvable — étape SKIPPED."
      report_step "48n-custom-icons-experimental" "SKIPPED" "icône manquante : $f"
      return 0
    fi
  done

  local icons_dest="$MOUNT_DIR/Windows12/icons"
  mkdir -p "$icons_dest"
  for f in "${icon_files[@]}"; do
    if ! cp "$icons_src_dir/$f" "$icons_dest/$f"; then
      log_error "Échec de la copie de $f vers $icons_dest."
      report_step "48n-custom-icons-experimental" "FAILED" "copie échouée ($f)"
      return 1
    fi
  done

  if [[ "${HIVEX_AVAILABLE:-0}" -ne 1 ]]; then
    log_warn "hivex indisponible — icônes déposées mais clés de registre non écrites (SKIPPED partiel)."
    report_step "48n-custom-icons-experimental" "SKIPPED" "hivex indisponible, fichiers déposés seuls"
    return 0
  fi

  local ntuser_hive="$MOUNT_DIR/Users/Default/NTUSER.DAT"
  if [[ ! -f "$ntuser_hive" ]]; then
    log_warn "Ruche NTUSER.DAT du profil Default introuvable ($ntuser_hive) — icônes déposées mais clés non écrites."
    report_step "48n-custom-icons-experimental" "SKIPPED" "ruche absente, fichiers déposés seuls"
    return 0
  fi

  local set_val="${HIVEX_PYTHON:-/usr/bin/python3.12} $BUILDER_DIR/tools/hivex_set_value.py"
  local base='Software\Microsoft\Windows\CurrentVersion\Explorer\CLSID'
  local ok=1

  $set_val "$ntuser_hive" "${base}\\{645FF040-5081-101B-9F08-00AA002F954E}\\DefaultIcon" "empty" "string" 'C:\Windows12\icons\recycle-bin-empty.ico,0' \
    --create-keys >>"$LOG_FILE" 2>&1 || ok=0
  $set_val "$ntuser_hive" "${base}\\{645FF040-5081-101B-9F08-00AA002F954E}\\DefaultIcon" "full" "string" 'C:\Windows12\icons\recycle-bin-full.ico,0' \
    --create-keys >>"$LOG_FILE" 2>&1 || ok=0
  $set_val "$ntuser_hive" "${base}\\{20D04FE0-3AEA-1069-A2D8-08002B30309D}\\DefaultIcon" "" "string" 'C:\Windows12\icons\this-pc.ico,0' \
    --create-keys >>"$LOG_FILE" 2>&1 || ok=0
  $set_val "$ntuser_hive" "${base}\\{59031a47-3f72-44a7-89c5-5595fe6b30ee}\\DefaultIcon" "" "string" 'C:\Windows12\icons\user-files.ico,0' \
    --create-keys >>"$LOG_FILE" 2>&1 || ok=0
  $set_val "$ntuser_hive" "${base}\\{F02C1A0D-BE21-4350-88B0-7367FC96EF3C}\\DefaultIcon" "" "string" 'C:\Windows12\icons\network.ico,0' \
    --create-keys >>"$LOG_FILE" 2>&1 || ok=0

  if [[ "$ok" -eq 1 ]]; then
    log_info "5 icônes système déposées et activées (Corbeille vide/pleine, Ce PC, Fichiers utilisateur, Réseau)."
    report_step "48n-custom-icons-experimental" "OK" "5 icônes déposées + clés CLSID écrites, rendu réel au boot UNCONFIRMED"
  else
    log_warn "Échec partiel de l'écriture des clés d'icônes (voir $LOG_FILE)."
    report_step "48n-custom-icons-experimental" "PARTIAL" "échec partiel, voir log"
  fi
  return 0
}
