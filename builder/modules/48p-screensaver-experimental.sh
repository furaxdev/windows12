#!/usr/bin/env bash
# 48p-screensaver-experimental.sh — compile ET dépose l'écran de veille "Windows 12"
# (apps/screensaver/, vagues animées Bleu nuit/Violet/Magenta), activé via le mécanisme
# natif Windows (`Control Panel\Desktop\SCRNSAVE.EXE`) — un .scr est un .exe ordinaire
# renommé qui gère 3 arguments standard (/s plein écran, /p aperçu Panneau de
# configuration, /c configuration), aucun patch de binaire système.
#
# Backlog docs/FEATURES.md #91 : "Écran de veille custom (vagues animées)".
#
# ⚠️ Honnêteté : COMPILATION vérifiée réellement (dotnet publish, exécutable PE32+
# confirmé via `file`). Les 3 modes (/s, /p, /c) sont codés et compilent, mais leur
# fonctionnement réel (fermeture sur mouvement souris, intégration dans la mini-fenêtre
# d'aperçu du Panneau de configuration) reste `UNCONFIRMED` — pas de boot Windows
# possible dans cet environnement de dev.

module_48p_screensaver_experimental() {
  log_step "48p-screensaver-experimental : compilation + dépôt de l'écran de veille Windows 12 (EXPERIMENTAL)"

  local app_src_dir="$PROJECT_ROOT/apps/screensaver"
  local dest_dir="$MOUNT_DIR/Windows12/screensaver"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) compilerait $app_src_dir (dotnet publish -r win-x64) -> $dest_dir, puis activerait SCRNSAVE.EXE"
    report_step "48p-screensaver-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "$app_src_dir" ]]; then
    log_warn "Dossier source introuvable : $app_src_dir — étape SKIPPED."
    report_step "48p-screensaver-experimental" "SKIPPED" "source absente"
    return 0
  fi

  local dotnet_bin=""
  local candidates=()
  [[ -n "${DOTNET_ROOT:-}" ]] && candidates+=("$DOTNET_ROOT/dotnet")
  candidates+=("/opt/dotnet/dotnet")
  [[ -n "$(command -v dotnet 2>/dev/null)" ]] && candidates+=("$(command -v dotnet)")
  for candidate in "${candidates[@]}"; do
    if [[ -x "$candidate" ]]; then
      dotnet_bin="$candidate"
      break
    fi
  done
  if [[ -z "$dotnet_bin" ]]; then
    log_warn ".NET SDK introuvable — impossible de compiler apps/screensaver. Étape SKIPPED."
    report_step "48p-screensaver-experimental" "SKIPPED" ".NET SDK indisponible"
    return 0
  fi
  log_info ".NET SDK trouvé : $dotnet_bin ($("$dotnet_bin" --version 2>/dev/null))"

  log_info "Compilation de l'écran de veille (dotnet publish -r win-x64 --self-contained)..."
  local publish_dir="$app_src_dir/bin/Release/net8.0-windows/win-x64/publish"
  if ! DOTNET_CLI_TELEMETRY_OPTOUT=1 "$dotnet_bin" publish "$app_src_dir/Screensaver.csproj" \
      -c Release -r win-x64 --self-contained true >>"$LOG_FILE" 2>&1; then
    log_warn "Échec de la compilation de apps/screensaver (voir $LOG_FILE) — étape SKIPPED, rien déposé."
    report_step "48p-screensaver-experimental" "SKIPPED" "échec compilation dotnet"
    return 0
  fi
  if [[ ! -f "$publish_dir/Windows12Screensaver.exe" ]]; then
    log_warn "Compilation dotnet réussie mais Windows12Screensaver.exe introuvable dans $publish_dir — étape SKIPPED."
    report_step "48p-screensaver-experimental" "SKIPPED" "exe absent après compilation"
    return 0
  fi

  mkdir -p "$dest_dir"
  # .scr = .exe renommé (mécanisme natif, pas une conversion de format) — déposé
  # directement sous ce nom, pas de renommage après-coup nécessaire côté Windows.
  cp "$publish_dir/Windows12Screensaver.exe" "$dest_dir/Windows12.scr"
  log_info "Écran de veille déposé : C:\\Windows12\\screensaver\\Windows12.scr"

  if [[ "${HIVEX_AVAILABLE:-0}" -ne 1 ]]; then
    log_warn "hivex indisponible — .scr déposé mais clés de registre non écrites (SKIPPED partiel)."
    report_step "48p-screensaver-experimental" "SKIPPED" "hivex indisponible, fichier déposé seul"
    return 0
  fi

  local ntuser_hive="$MOUNT_DIR/Users/Default/NTUSER.DAT"
  if [[ ! -f "$ntuser_hive" ]]; then
    log_warn "Ruche NTUSER.DAT du profil Default introuvable ($ntuser_hive) — .scr déposé mais non activé."
    report_step "48p-screensaver-experimental" "SKIPPED" "ruche absente, fichier déposé seul"
    return 0
  fi

  local set_val="${HIVEX_PYTHON:-/usr/bin/python3.12} $BUILDER_DIR/tools/hivex_set_value.py"
  local ok=1
  $set_val "$ntuser_hive" 'Control Panel\Desktop' "SCRNSAVE.EXE" "string" 'C:\Windows12\screensaver\Windows12.scr' \
    --create-keys >>"$LOG_FILE" 2>&1 || ok=0
  $set_val "$ntuser_hive" 'Control Panel\Desktop' "ScreenSaveActive" "string" "1" \
    --create-keys >>"$LOG_FILE" 2>&1 || ok=0
  $set_val "$ntuser_hive" 'Control Panel\Desktop' "ScreenSaveTimeOut" "string" "600" \
    --create-keys >>"$LOG_FILE" 2>&1 || ok=0

  if [[ "$ok" -eq 1 ]]; then
    log_info "Écran de veille Windows 12 activé (profil Default, 10 min d'inactivité)."
    report_step "48p-screensaver-experimental" "OK" ".scr compilé+déposé+activé, rendu réel UNCONFIRMED"
  else
    log_warn "Échec partiel de l'activation (voir $LOG_FILE)."
    report_step "48p-screensaver-experimental" "PARTIAL" "échec partiel, voir log"
  fi
  return 0
}
