#!/usr/bin/env bash
# 48q-health-report-experimental.sh — compile ET dépose l'app "Rapport de santé système"
# (apps/health-report/), lancée au premier login via FirstLogon.ps1 (déjà le point
# d'accroche établi pour tout ce qui doit tourner une fois après l'installation).
#
# Backlog docs/FEATURES.md #83 : "Rapport de santé système (espace disque, RAM,
# température) au démarrage" — app séparée, aucune modification du vrai système.
#
# ⚠️ Honnêteté : COMPILATION vérifiée réellement (dotnet publish, PE32+ confirmé). Les
# lectures (DriveInfo, WMI Win32_OperatingSystem/Win32_Processor/MSAcpi_
# ThermalZoneTemperature) sont de VRAIES API Windows, pas des valeurs inventées — mais la
# température n'est disponible sur aucune machine, l'app l'affiche honnêtement comme
# telle plutôt que de l'omettre silencieusement ou d'inventer une valeur. Rendu réel sur
# un Windows démarré `UNCONFIRMED`, pas de boot possible dans cet environnement de dev.

module_48q_health_report_experimental() {
  log_step "48q-health-report-experimental : compilation + dépôt du rapport de santé système (EXPERIMENTAL)"

  local app_src_dir="$PROJECT_ROOT/apps/health-report"
  local dest_dir="$MOUNT_DIR/Windows12/health-report"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) compilerait $app_src_dir (dotnet publish -r win-x64) -> $dest_dir"
    report_step "48q-health-report-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "$app_src_dir" ]]; then
    log_warn "Dossier source introuvable : $app_src_dir — étape SKIPPED."
    report_step "48q-health-report-experimental" "SKIPPED" "source absente"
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
    log_warn ".NET SDK introuvable — impossible de compiler apps/health-report. Étape SKIPPED."
    report_step "48q-health-report-experimental" "SKIPPED" ".NET SDK indisponible"
    return 0
  fi
  log_info ".NET SDK trouvé : $dotnet_bin ($("$dotnet_bin" --version 2>/dev/null))"

  log_info "Compilation du rapport de santé système (dotnet publish -r win-x64 --self-contained)..."
  local publish_dir="$app_src_dir/bin/Release/net8.0-windows/win-x64/publish"
  if ! DOTNET_CLI_TELEMETRY_OPTOUT=1 "$dotnet_bin" publish "$app_src_dir/HealthReport.csproj" \
      -c Release -r win-x64 --self-contained true >>"$LOG_FILE" 2>&1; then
    log_warn "Échec de la compilation de apps/health-report (voir $LOG_FILE) — étape SKIPPED, rien déposé."
    report_step "48q-health-report-experimental" "SKIPPED" "échec compilation dotnet"
    return 0
  fi
  if [[ ! -f "$publish_dir/Windows12HealthReport.exe" ]]; then
    log_warn "Compilation dotnet réussie mais Windows12HealthReport.exe introuvable dans $publish_dir — étape SKIPPED."
    report_step "48q-health-report-experimental" "SKIPPED" "exe absent après compilation"
    return 0
  fi

  mkdir -p "$dest_dir"
  cp "$publish_dir/Windows12HealthReport.exe" "$dest_dir/Windows12HealthReport.exe"
  log_info "Exécutable déposé : C:\\Windows12\\health-report\\Windows12HealthReport.exe"

  local desktop_dir="$MOUNT_DIR/Users/Public/Desktop"
  if [[ -d "$desktop_dir" ]]; then
    cat > "$desktop_dir/Rapport de sante systeme.bat" <<'EOF'
@echo off
start "" "C:\Windows12\health-report\Windows12HealthReport.exe"
EOF
    log_info "Raccourci bureau déposé : 'Rapport de sante systeme.bat'"
    report_step "48q-health-report-experimental" "OK" "exe compilé+déposé + raccourci bureau (rendu réel UNCONFIRMED)"
  else
    log_warn "Dossier Bureau public introuvable ($desktop_dir) — exe déposé mais pas de raccourci."
    report_step "48q-health-report-experimental" "PARTIAL" "exe déposé, raccourci bureau SKIPPED (dossier absent)"
  fi
  return 0
}
