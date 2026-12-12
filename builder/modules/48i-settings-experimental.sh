#!/usr/bin/env bash
# 48i-settings-experimental.sh — compile ET dépose "Furax Settings" (apps/settings/), notre
# propre panneau de réglages visuellement restylé (vagues, cartes vitrées), à côté du vrai
# Windows Settings (Win+I) qui reste entièrement intact.
#
# Demande explicite de FuraxDev (12/12/2026) : "faut faire les settings (Win+I)
# personnalisé" -> précisé "je parle de Paramètres Windows je veux le restyler" -> insisté
# "ON MODIFIE LE SETTINGS.EXE ET ON FAIT ENORMEMENT DE TESTS" -> refusé pour le vrai binaire
# (SystemSettings.exe, paquet MSIX signé Microsoft — même ligne rouge que setup.exe/oobe.exe
# tenue depuis le début du projet : aucun volume de tests ne compense l'absence totale de
# moyen de VALIDER un patch sur un composant signé dans un environnement sans boot Windows
# possible). Implémenté à la place : cette app séparée, jamais un patch, jamais une
# interception du raccourci Win+I lui-même.
#
# Regroupe les réglages déjà réels ailleurs dans le projet (thème/accent/fond d'écran/police
# — mêmes mécanismes qu'apps/oobe-welcome, voir son NativeMethods.cs) + bascules de
# démarrage automatique pour Cortana/Taskbar (ajoute/retire leur seule clé Run, ne lance/
# n'arrête rien tout de suite).
#
# Accroche : raccourci bureau (.bat texte, même pattern que les raccourcis déjà utilisés
# dans ce projet — simple et fiable à générer offline, pas de .lnk binaire).
#
# ⚠️ Honnêteté : COMPILATION vérifiée réellement (dotnet publish, exécutable PE32+ confirmé
# via `file`). Les contrôles de personnalisation réutilisent des mécanismes déjà vérifiés
# (registre) ailleurs dans ce projet. Le RENDU RÉEL et le fonctionnement des bascules sur un
# Windows démarré restent `UNCONFIRMED` — pas de boot Windows complet possible ici.

module_48i_settings_experimental() {
  log_step "48i-settings-experimental : compilation + dépôt de notre panneau de réglages 'Furax Settings' (EXPERIMENTAL)"

  local app_src_dir="$PROJECT_ROOT/apps/settings"
  local dest_dir="$MOUNT_DIR/Windows12/settings"
  local desktop_dir="$MOUNT_DIR/Users/Public/Desktop"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) compilerait $app_src_dir (dotnet publish -r win-x64) -> $dest_dir"
    log_info "(dry-run) déposerait un raccourci bureau 'Furax Settings.bat'"
    report_step "48i-settings-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "$app_src_dir" ]]; then
    log_warn "Dossier source introuvable : $app_src_dir — étape SKIPPED."
    report_step "48i-settings-experimental" "SKIPPED" "source absente"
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
    log_warn ".NET SDK introuvable — impossible de compiler apps/settings. Étape SKIPPED."
    report_step "48i-settings-experimental" "SKIPPED" ".NET SDK indisponible"
    return 0
  fi
  log_info ".NET SDK trouvé : $dotnet_bin ($("$dotnet_bin" --version 2>/dev/null))"

  log_info "Compilation de Furax Settings (dotnet publish -r win-x64 --self-contained)..."
  local publish_dir="$app_src_dir/bin/Release/net8.0-windows/win-x64/publish"
  if ! DOTNET_CLI_TELEMETRY_OPTOUT=1 "$dotnet_bin" publish "$app_src_dir/Settings.csproj" \
      -c Release -r win-x64 --self-contained true >>"$LOG_FILE" 2>&1; then
    log_warn "Échec de la compilation de apps/settings (voir $LOG_FILE) — étape SKIPPED, rien déposé."
    report_step "48i-settings-experimental" "SKIPPED" "échec compilation dotnet"
    return 0
  fi
  if [[ ! -f "$publish_dir/FuraxSettings.exe" ]]; then
    log_warn "Compilation dotnet réussie mais FuraxSettings.exe introuvable dans $publish_dir — étape SKIPPED."
    report_step "48i-settings-experimental" "SKIPPED" "exe absent après compilation"
    return 0
  fi

  mkdir -p "$dest_dir"
  cp "$publish_dir/FuraxSettings.exe" "$dest_dir/FuraxSettings.exe"
  log_info "Exécutable déposé : C:\\Windows12\\settings\\FuraxSettings.exe"

  if [[ -d "$desktop_dir" ]]; then
    cat > "$desktop_dir/Furax Settings.bat" <<'EOF'
@echo off
start "" "C:\Windows12\settings\FuraxSettings.exe"
EOF
    log_info "Raccourci bureau déposé : 'Furax Settings.bat'"
    report_step "48i-settings-experimental" "OK" "exe compilé+déposé + raccourci bureau (rendu réel UNCONFIRMED)"
  else
    log_warn "Dossier Bureau public introuvable ($desktop_dir) — exe déposé mais pas de raccourci."
    report_step "48i-settings-experimental" "PARTIAL" "exe déposé, raccourci bureau SKIPPED (dossier absent)"
  fi
  return 0
}
