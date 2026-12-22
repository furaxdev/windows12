#!/usr/bin/env bash
# 48y-file-manager-experimental.sh — compile ET dépose "File explorer Windows 12"
# (apps/file-manager/), reproduction fidèle de l'Explorateur de la vidéo concept
# (frame 06:44) : fenêtre acrylic native, sidebar Pinned/Tags, tuiles "Quick access".
#
# Demande explicite de FuraxDev (22/12/2026) : un explorateur IDENTIQUE à la vidéo. NE
# remplace PAS explorer.exe (le shell système signé — jamais touché) : c'est une app
# séparée, lancée via raccourci. Les icônes sont les VRAIES icônes Windows 11 chargées au
# runtime depuis la machine (SHGetFileInfo / shell image list), aucune icône Microsoft
# n'est embarquée dans le dépôt.
#
# ⚠️ Honnêteté : COMPILATION vérifiée (PE32+). Le rendu visuel réel (acrylic + chargement
# des vraies icônes shell) ne se produit que sur un vrai Windows — vérifiable via la
# capture d'écran du job CI windows-runtime-tests (artefact file-explorer-screenshot),
# pas dans cet environnement de dev Linux.

module_48y_file_manager_experimental() {
  log_step "48y-file-manager-experimental : compilation + dépôt du File explorer Windows 12 (EXPERIMENTAL)"

  local app_src_dir="$PROJECT_ROOT/apps/file-manager"
  local dest_dir="$MOUNT_DIR/Windows12/file-manager"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) compilerait $app_src_dir (dotnet publish -r win-x64) -> $dest_dir + raccourci bureau"
    report_step "48y-file-manager-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "${MOUNT_DIR:-}" ]]; then
    log_warn "\$MOUNT_DIR introuvable — étape SKIPPED."
    report_step "48y-file-manager-experimental" "SKIPPED" "MOUNT_DIR absent"
    return 0
  fi
  if [[ ! -d "$app_src_dir" ]]; then
    log_warn "Dossier source introuvable : $app_src_dir — étape SKIPPED."
    report_step "48y-file-manager-experimental" "SKIPPED" "source absente"
    return 0
  fi

  local dotnet_bin=""
  local candidates=()
  [[ -n "${DOTNET_ROOT:-}" ]] && candidates+=("$DOTNET_ROOT/dotnet")
  candidates+=("/opt/dotnet/dotnet")
  [[ -n "$(command -v dotnet 2>/dev/null)" ]] && candidates+=("$(command -v dotnet)")
  for candidate in "${candidates[@]}"; do
    if [[ -x "$candidate" ]]; then dotnet_bin="$candidate"; break; fi
  done
  if [[ -z "$dotnet_bin" ]]; then
    log_warn ".NET SDK introuvable — impossible de compiler apps/file-manager. Étape SKIPPED."
    report_step "48y-file-manager-experimental" "SKIPPED" ".NET SDK indisponible"
    return 0
  fi
  log_info ".NET SDK trouvé : $dotnet_bin ($("$dotnet_bin" --version 2>/dev/null))"

  log_info "Compilation du File explorer (dotnet publish -r win-x64 --self-contained)..."
  local publish_dir="$app_src_dir/bin/Release/net8.0-windows/win-x64/publish"
  if ! DOTNET_CLI_TELEMETRY_OPTOUT=1 "$dotnet_bin" publish "$app_src_dir/FileManager.csproj" \
      -c Release -r win-x64 --self-contained true >>"$LOG_FILE" 2>&1; then
    log_warn "Échec de la compilation de apps/file-manager (voir $LOG_FILE) — étape SKIPPED."
    report_step "48y-file-manager-experimental" "SKIPPED" "échec compilation dotnet"
    return 0
  fi
  if [[ ! -f "$publish_dir/Windows12Files.exe" ]]; then
    log_warn "Compilation réussie mais Windows12Files.exe introuvable dans $publish_dir — étape SKIPPED."
    report_step "48y-file-manager-experimental" "SKIPPED" "exe absent après compilation"
    return 0
  fi

  mkdir -p "$dest_dir"
  cp "$publish_dir/Windows12Files.exe" "$dest_dir/Windows12Files.exe"
  log_info "Exécutable déposé : C:\\Windows12\\file-manager\\Windows12Files.exe"

  local desktop_dir="$MOUNT_DIR/Users/Public/Desktop"
  if [[ -d "$desktop_dir" ]]; then
    cat > "$desktop_dir/Fichiers Windows 12.bat" <<'BATEOF'
@echo off
start "" "C:\Windows12\file-manager\Windows12Files.exe"
BATEOF
    log_info "Raccourci bureau déposé : 'Fichiers Windows 12.bat'"
    report_step "48y-file-manager-experimental" "OK" "exe compilé+déposé + raccourci (rendu réel via CI screenshot)"
  else
    log_warn "Dossier Bureau public introuvable — exe déposé mais pas de raccourci."
    report_step "48y-file-manager-experimental" "PARTIAL" "exe déposé, raccourci SKIPPED"
  fi
  return 0
}
