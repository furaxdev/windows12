#!/usr/bin/env bash
# 48o-startup-sound-experimental.sh — dépose un son de démarrage "Windows 12" (chime
# synthétisé, 100% original, voir builder/tools/gen_startup_sound.py) et l'active via le
# mécanisme natif de thème sonore Windows — aucun patch de binaire.
#
# Backlog docs/FEATURES.md #90 : "Sons de démarrage custom".
#
# Deux réglages nécessaires (confirmés par plusieurs sources communautaires concordantes
# pour le premier, mécanisme de thème sonore natif documenté pour le second) :
# - HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System\DisableStartupSound=0
#   (DWORD) : force l'activation du son de démarrage pour tous les comptes (Windows 11 le
#   laisse au choix de l'utilisateur par défaut, parfois désactivé par l'OEM).
# - HKCU\AppEvents\Schemes\Apps\.Default\WindowsLogon\.Current (valeur par défaut) =
#   chemin vers notre .wav (profil Default, hérité par tout nouveau compte à l'OOBE).

module_48o_startup_sound_experimental() {
  log_step "48o-startup-sound-experimental : son de démarrage Windows 12 (EXPERIMENTAL)"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) déposerait windows12-startup.wav et activerait le thème sonore (SOFTWARE + Default)"
    report_step "48o-startup-sound-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "${MOUNT_DIR:-}" ]]; then
    log_warn "\$MOUNT_DIR introuvable — étape SKIPPED."
    report_step "48o-startup-sound-experimental" "SKIPPED" "MOUNT_DIR absent"
    return 0
  fi

  local sound_src="$PROJECT_ROOT/assets/sounds/windows12-startup.wav"
  if [[ ! -f "$sound_src" ]]; then
    log_warn "assets/sounds/windows12-startup.wav introuvable — étape SKIPPED."
    report_step "48o-startup-sound-experimental" "SKIPPED" "fichier son absent du dépôt"
    return 0
  fi

  local sounds_dest="$MOUNT_DIR/Windows12/sounds"
  mkdir -p "$sounds_dest"
  if ! cp "$sound_src" "$sounds_dest/windows12-startup.wav"; then
    log_error "Échec de la copie du son vers $sounds_dest."
    report_step "48o-startup-sound-experimental" "FAILED" "copie échouée"
    return 1
  fi

  if [[ "${HIVEX_AVAILABLE:-0}" -ne 1 ]]; then
    log_warn "hivex indisponible — son déposé mais clés de registre non écrites (SKIPPED partiel)."
    report_step "48o-startup-sound-experimental" "SKIPPED" "hivex indisponible, fichier déposé seul"
    return 0
  fi

  local set_val="${HIVEX_PYTHON:-/usr/bin/python3.12} $BUILDER_DIR/tools/hivex_set_value.py"
  local ok=1

  local software_hive="$MOUNT_DIR/Windows/System32/config/SOFTWARE"
  if [[ -f "$software_hive" ]]; then
    $set_val "$software_hive" 'Microsoft\Windows\CurrentVersion\Policies\System' "DisableStartupSound" "dword" "0" \
      --create-keys >>"$LOG_FILE" 2>&1 || ok=0
  else
    log_warn "Ruche SOFTWARE introuvable ($software_hive) — activation forcée du son ignorée."
    ok=0
  fi

  local ntuser_hive="$MOUNT_DIR/Users/Default/NTUSER.DAT"
  if [[ -f "$ntuser_hive" ]]; then
    $set_val "$ntuser_hive" 'AppEvents\Schemes\Apps\.Default\WindowsLogon' ".Current" "string" 'C:\Windows12\sounds\windows12-startup.wav' \
      --create-keys >>"$LOG_FILE" 2>&1 || ok=0
  else
    log_warn "Ruche NTUSER.DAT du profil Default introuvable ($ntuser_hive) — association du son ignorée."
    ok=0
  fi

  if [[ "$ok" -eq 1 ]]; then
    log_info "Son de démarrage Windows 12 déposé et activé (profil Default + policy SOFTWARE)."
    report_step "48o-startup-sound-experimental" "OK" "son déposé + activé, rendu réel au boot UNCONFIRMED"
  else
    log_warn "Échec partiel (voir $LOG_FILE) — fichier déposé mais au moins une clé non écrite."
    report_step "48o-startup-sound-experimental" "PARTIAL" "échec partiel, voir log"
  fi
  return 0
}
