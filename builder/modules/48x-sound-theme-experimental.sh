#!/usr/bin/env bash
# 48x-sound-theme-experimental.sh — complète le thème sonore "Windows 12" (notification
# + erreur, en plus du son de démarrage déjà fait par 48o) via le mécanisme natif de
# thème sonore Windows (AppEvents\Schemes\Apps) — aucun patch de binaire.
#
# Backlog docs/FEATURES.md #71 : "Thème sonore complet (démarrage, notifications, erreurs)".
#
# Événements utilisés (noms de clés AppEvents natifs, stables depuis Windows 95 — même
# niveau de confiance que WindowsLogon déjà utilisé par 48o, pas une valeur devinée) :
# - SystemNotification : son de notification générique.
# - SystemExclamation : son d'avertissement/erreur classique ("ding").
# Sons synthétisés 100% originaux, voir builder/tools/gen_sound_theme.py.

module_48x_sound_theme_experimental() {
  log_step "48x-sound-theme-experimental : thème sonore Windows 12 — notification + erreur (EXPERIMENTAL)"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) déposerait windows12-{notification,error}.wav et activerait SystemNotification/SystemExclamation (Default)"
    report_step "48x-sound-theme-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "${MOUNT_DIR:-}" ]]; then
    log_warn "\$MOUNT_DIR introuvable — étape SKIPPED."
    report_step "48x-sound-theme-experimental" "SKIPPED" "MOUNT_DIR absent"
    return 0
  fi

  local notif_src="$PROJECT_ROOT/assets/sounds/windows12-notification.wav"
  local error_src="$PROJECT_ROOT/assets/sounds/windows12-error.wav"
  if [[ ! -f "$notif_src" || ! -f "$error_src" ]]; then
    log_warn "assets/sounds/windows12-{notification,error}.wav introuvable(s) — étape SKIPPED."
    report_step "48x-sound-theme-experimental" "SKIPPED" "fichiers son absents du dépôt"
    return 0
  fi

  local sounds_dest="$MOUNT_DIR/Windows12/sounds"
  mkdir -p "$sounds_dest"
  if ! cp "$notif_src" "$sounds_dest/windows12-notification.wav" || ! cp "$error_src" "$sounds_dest/windows12-error.wav"; then
    log_error "Échec de la copie des sons vers $sounds_dest."
    report_step "48x-sound-theme-experimental" "FAILED" "copie échouée"
    return 1
  fi

  if [[ "${HIVEX_AVAILABLE:-0}" -ne 1 ]]; then
    log_warn "hivex indisponible — sons déposés mais clés de registre non écrites (SKIPPED partiel)."
    report_step "48x-sound-theme-experimental" "SKIPPED" "hivex indisponible, fichiers déposés seuls"
    return 0
  fi

  local ntuser_hive="$MOUNT_DIR/Users/Default/NTUSER.DAT"
  if [[ ! -f "$ntuser_hive" ]]; then
    log_warn "Ruche NTUSER.DAT du profil Default introuvable — clés SKIPPED."
    report_step "48x-sound-theme-experimental" "PARTIAL" "fichiers déposés, ruche absente"
    return 0
  fi

  local set_val="${HIVEX_PYTHON:-/usr/bin/python3.12} $BUILDER_DIR/tools/hivex_set_value.py"
  local ok=1
  $set_val "$ntuser_hive" 'AppEvents\Schemes\Apps\.Default\SystemNotification' ".Current" "string" 'C:\Windows12\sounds\windows12-notification.wav' \
    --create-keys >>"$LOG_FILE" 2>&1 || ok=0
  $set_val "$ntuser_hive" 'AppEvents\Schemes\Apps\.Default\SystemExclamation' ".Current" "string" 'C:\Windows12\sounds\windows12-error.wav' \
    --create-keys >>"$LOG_FILE" 2>&1 || ok=0

  if [[ "$ok" -eq 1 ]]; then
    log_info "Sons de notification/erreur Windows 12 déposés et activés (profil Default)."
    report_step "48x-sound-theme-experimental" "OK" "sons déposés + activés, rendu réel au boot UNCONFIRMED"
  else
    log_warn "Échec partiel (voir $LOG_FILE)."
    report_step "48x-sound-theme-experimental" "PARTIAL" "échec partiel, voir log"
  fi
  return 0
}
