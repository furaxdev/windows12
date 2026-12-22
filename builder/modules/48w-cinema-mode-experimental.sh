#!/usr/bin/env bash
# 48w-cinema-mode-experimental.sh — "Mode Cinéma" (backlog docs/FEATURES.md #69 :
# "assombrit l'écran, désactive notifications en un raccourci").
#
# Scope honnête : la description d'origine évoquait aussi "Focus Assist", mais son
# réglage réel est un blob binaire non documenté officiellement (même catégorie de
# risque que UserPreferencesMask, déjà refusé ailleurs dans ce projet plutôt que
# deviné) — donc PAS touché ici. Ce module se limite à deux mécanismes réels et
# documentés : désactiver les notifications toast (HKCU\...\PushNotifications\
# ToastEnabled, DWORD) et baisser la luminosité (WMI WmiMonitorBrightnessMethods).
# Un script "bascule" (toggle) : relancé, il restaure l'état précédent.
#
# Opère sur $MOUNT_DIR (install.wim monté) : dépose le script dans
# C:\Windows12\cinema-mode\ et un raccourci bureau dans le profil Default/Public.

module_48w_cinema_mode_experimental() {
  log_step "48w-cinema-mode-experimental : bascule Mode Cinéma (EXPERIMENTAL)"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) déposerait CinemaMode.ps1 + raccourci 'Mode Cinema Windows 12.bat'"
    report_step "48w-cinema-mode-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "${MOUNT_DIR:-}" ]]; then
    log_warn "\$MOUNT_DIR introuvable — étape SKIPPED."
    report_step "48w-cinema-mode-experimental" "SKIPPED" "MOUNT_DIR absent"
    return 0
  fi

  local dest_dir="$MOUNT_DIR/Windows12/cinema-mode"
  mkdir -p "$dest_dir"
  cat > "$dest_dir/CinemaMode.ps1" <<'PSEOF'
# Bascule "Mode Cinema" : relance = retour a l'etat normal.
# Desactive/reactive les notifications toast (cle native documentee) et baisse/
# restaure la luminosite (WMI standard). N'y touche PAS : Focus Assist (format
# registre non documente officiellement, risque de casser le reglage).
$stateFile = Join-Path $env:LOCALAPPDATA "Windows12\cinema-mode-state.txt"
$toastKey = "HKCU:\Software\Microsoft\Windows\CurrentVersion\PushNotifications"

try {
    $brightnessMethods = Get-CimInstance -Namespace root/WMI -ClassName WmiMonitorBrightnessMethods -ErrorAction SilentlyContinue
    $brightnessInfo = Get-CimInstance -Namespace root/WMI -ClassName WmiMonitorBrightness -ErrorAction SilentlyContinue
} catch {
    $brightnessMethods = $null
    $brightnessInfo = $null
}

if (Test-Path $stateFile) {
    # Deja en mode cinema -> on restaure.
    $prevBrightness = Get-Content $stateFile -ErrorAction SilentlyContinue
    try { Set-ItemProperty -Path $toastKey -Name "ToastEnabled" -Value 1 -Type DWord -ErrorAction Stop } catch {}
    if ($brightnessMethods -and $prevBrightness) {
        try { $brightnessMethods.WmiSetBrightness(1, [int]$prevBrightness) } catch {}
    }
    Remove-Item $stateFile -Force -ErrorAction SilentlyContinue
    Write-Host "Mode Cinema desactive."
} else {
    # Pas encore en mode cinema -> on l'active.
    $currentBrightness = if ($brightnessInfo) { $brightnessInfo.CurrentBrightness } else { 50 }
    New-Item -Path (Split-Path $stateFile) -ItemType Directory -Force -ErrorAction SilentlyContinue | Out-Null
    Set-Content -Path $stateFile -Value $currentBrightness
    try { Set-ItemProperty -Path $toastKey -Name "ToastEnabled" -Value 0 -Type DWord -ErrorAction Stop } catch {}
    if ($brightnessMethods) {
        try { $brightnessMethods.WmiSetBrightness(1, 10) } catch {}
    }
    Write-Host "Mode Cinema active (notifications coupees, luminosite reduite)."
}
PSEOF

  local desktop_dir="$MOUNT_DIR/Users/Public/Desktop"
  if [[ -d "$desktop_dir" ]]; then
    cat > "$desktop_dir/Mode Cinema Windows 12.bat" <<'BATEOF'
@echo off
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "C:\Windows12\cinema-mode\CinemaMode.ps1"
BATEOF
    log_info "Script + raccourci déposés ('Mode Cinema Windows 12.bat')."
    report_step "48w-cinema-mode-experimental" "OK" "script+raccourci déposés (rendu réel UNCONFIRMED, portée réduite : pas de Focus Assist)"
  else
    log_warn "Dossier Bureau public introuvable — script déposé mais pas de raccourci."
    report_step "48w-cinema-mode-experimental" "PARTIAL" "script seul, raccourci SKIPPED"
  fi
  return 0
}
