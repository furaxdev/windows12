#!/usr/bin/env bash
# 48v-assistant-shortcut-experimental.sh — raccourci "Assistant Windows 12" configurable
# (backlog docs/FEATURES.md #65 : "Raccourci 'Assistant' configurable (ouvre l'app IA de
# son choix)").
#
# Mécanisme : une clé de registre HKCU\Software\Windows12\AssistantPath (string) pointe
# vers l'exécutable à lancer (par défaut C:\Windows12\cortana\Cortana.exe, déposé par
# 48d-cortana-experimental.sh si ce flag est actif) + un raccourci bureau qui lit cette
# clé et lance l'exécutable qu'elle désigne. "Configurable" = changer la valeur de la clé
# (un utilisateur peut la repointer vers n'importe quelle autre app IA de son choix).
#
# Opère sur $MOUNT_DIR (install.wim monté) : écrit dans le profil Default (NTUSER.DAT,
# hérité par tout nouveau compte) + dépose le raccourci sur le Bureau public.

module_48v_assistant_shortcut_experimental() {
  log_step "48v-assistant-shortcut-experimental : raccourci Assistant configurable (EXPERIMENTAL)"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) écrirait HKCU\\Software\\Windows12\\AssistantPath + déposerait 'Assistant Windows 12.bat' sur le Bureau public"
    report_step "48v-assistant-shortcut-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "${MOUNT_DIR:-}" ]]; then
    log_warn "\$MOUNT_DIR introuvable — étape SKIPPED."
    report_step "48v-assistant-shortcut-experimental" "SKIPPED" "MOUNT_DIR absent"
    return 0
  fi

  local reg_ok=0
  if [[ "${HIVEX_AVAILABLE:-0}" -eq 1 ]]; then
    local ntuser_hive="$MOUNT_DIR/Users/Default/NTUSER.DAT"
    if [[ -f "$ntuser_hive" ]]; then
      local set_val="${HIVEX_PYTHON:-/usr/bin/python3.12} $BUILDER_DIR/tools/hivex_set_value.py"
      if $set_val "$ntuser_hive" 'Software\Windows12' "AssistantPath" "string" \
           'C:\Windows12\cortana\Cortana.exe' --create-keys >>"$LOG_FILE" 2>&1; then
        reg_ok=1
        log_info "Clé HKCU\\Software\\Windows12\\AssistantPath écrite (valeur par défaut : Cortana locale)."
      else
        log_warn "Échec de l'écriture de la clé AssistantPath (voir $LOG_FILE)."
      fi
    else
      log_warn "Ruche NTUSER.DAT du profil Default introuvable — clé AssistantPath SKIPPED."
    fi
  else
    log_warn "hivex indisponible — clé AssistantPath SKIPPED."
  fi

  local desktop_dir="$MOUNT_DIR/Users/Public/Desktop"
  if [[ ! -d "$desktop_dir" ]]; then
    log_warn "Dossier Bureau public introuvable ($desktop_dir) — raccourci SKIPPED."
    report_step "48v-assistant-shortcut-experimental" "PARTIAL" "clé registre seule (dossier Bureau absent)"
    return 0
  fi

  cat > "$desktop_dir/Assistant Windows 12.bat" <<'BATEOF'
@echo off
setlocal
for /f "usebackq tokens=2,*" %%A in (`reg query "HKCU\Software\Windows12" /v AssistantPath 2^>nul ^| findstr AssistantPath`) do set "ASSISTANT_PATH=%%B"
if not defined ASSISTANT_PATH (
  echo Aucun assistant configure. Definis HKCU\Software\Windows12\AssistantPath.
  pause
  exit /b 1
)
if not exist "%ASSISTANT_PATH%" (
  echo Assistant introuvable : %ASSISTANT_PATH%
  pause
  exit /b 1
)
start "" "%ASSISTANT_PATH%"
BATEOF
  log_info "Raccourci déposé : 'Assistant Windows 12.bat' (lit HKCU\\Software\\Windows12\\AssistantPath, configurable par l'utilisateur)."

  if [[ "$reg_ok" -eq 1 ]]; then
    report_step "48v-assistant-shortcut-experimental" "OK" "clé registre + raccourci déposés (rendu réel au boot UNCONFIRMED)"
  else
    report_step "48v-assistant-shortcut-experimental" "PARTIAL" "raccourci déposé, clé registre SKIPPED"
  fi
  return 0
}
