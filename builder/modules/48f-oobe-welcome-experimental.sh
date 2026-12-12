#!/usr/bin/env bash
# 48f-oobe-welcome-experimental.sh — compile ET dépose "OobeWelcome" (apps/oobe-welcome/),
# notre propre écran affiché au tout premier login, à la place du vrai OOBE Windows.
#
# Demande explicite de FuraxDev (12/12/2026) : "Justement on modifie le OBBE.exe ! Pour add
# des étapes / styliser" — refusé pour le VRAI oobe.exe/CloudExperienceHost.exe (composant
# signé Microsoft, même règle que setup.exe/SetupPlatform.exe : un bug y laisserait
# l'utilisateur avec un Windows fraîchement installé et bloqué, aucun moyen de le tester
# dans cet environnement, même avec des runners Windows GitHub Actions — ce sont des VM déjà
# installées, pas des machines fraîches rebootables en vrai OOBE). Implémenté à la place :
# notre propre app, lancée APRÈS que le vrai OOBE (rendu invisible par autounattend.xml —
# voir assets/unattend/autounattend.xml, compte local auto-créé, écrans Online
# Account/OEM/Wi-Fi sautés) ait déjà entièrement terminé. Jamais un patch du composant
# système.
#
# Mécanisme de dépôt : identique aux modules 48/48d (compile à la volée, jamais de binaire
# committé). L'ACCROCHE, elle, se fait via builder/modules/41-first-logon.sh /
# scripts/first-logon/FirstLogon.ps1, qui lance C:\Windows12\oobe-welcome\OobeWelcome.exe
# au premier login s'il existe (repli sur un simple message si absent/flag désactivé) — ce
# module-ci n'écrit donc AUCUNE clé de registre lui-même, juste le dépôt du fichier.
#
# ⚠️ Honnêteté : la COMPILATION est vérifiée réellement (dotnet publish, exécutable PE32+
# confirmé via `file`). Les écrans "Personnaliser" appliquent RÉELLEMENT les réglages
# registre (mêmes clés que 46-theme.sh, déjà validées par hivexget) + le fond d'écran via
# SystemParametersInfo (API Win32 publique) — logique identique à celle déjà utilisée dans
# ce projet, mais son exécution réelle sur un Windows démarré reste UNCONFIRMED (pas de boot
# Windows complet possible dans cet environnement). Voir docs/FEATURES.md.

module_48f_oobe_welcome_experimental() {
  log_step "48f-oobe-welcome-experimental : compilation + dépôt de notre propre écran de premier login (EXPERIMENTAL)"

  local app_src_dir="$PROJECT_ROOT/apps/oobe-welcome"
  local dest_dir="$MOUNT_DIR/Windows12/oobe-welcome"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) compilerait $app_src_dir (dotnet publish -r win-x64) -> $dest_dir"
    report_step "48f-oobe-welcome-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "$app_src_dir" ]]; then
    log_warn "Dossier source introuvable : $app_src_dir — étape SKIPPED."
    report_step "48f-oobe-welcome-experimental" "SKIPPED" "source absente"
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
    log_warn ".NET SDK introuvable — impossible de compiler apps/oobe-welcome. Étape SKIPPED."
    report_step "48f-oobe-welcome-experimental" "SKIPPED" ".NET SDK indisponible"
    return 0
  fi
  log_info ".NET SDK trouvé : $dotnet_bin ($("$dotnet_bin" --version 2>/dev/null))"

  log_info "Compilation de OobeWelcome (dotnet publish -r win-x64 --self-contained)..."
  local publish_dir="$app_src_dir/bin/Release/net8.0-windows/win-x64/publish"
  if ! DOTNET_CLI_TELEMETRY_OPTOUT=1 "$dotnet_bin" publish "$app_src_dir/OobeWelcome.csproj" \
      -c Release -r win-x64 --self-contained true >>"$LOG_FILE" 2>&1; then
    log_warn "Échec de la compilation de apps/oobe-welcome (voir $LOG_FILE) — étape SKIPPED, rien déposé."
    report_step "48f-oobe-welcome-experimental" "SKIPPED" "échec compilation dotnet"
    return 0
  fi
  if [[ ! -f "$publish_dir/OobeWelcome.exe" ]]; then
    log_warn "Compilation dotnet réussie mais OobeWelcome.exe introuvable dans $publish_dir — étape SKIPPED."
    report_step "48f-oobe-welcome-experimental" "SKIPPED" "exe absent après compilation"
    return 0
  fi

  mkdir -p "$dest_dir"
  cp "$publish_dir/OobeWelcome.exe" "$dest_dir/OobeWelcome.exe"
  log_info "Exécutable déposé : C:\\Windows12\\oobe-welcome\\OobeWelcome.exe — FirstLogon.ps1 (module 41) le lancera au premier login s'il le trouve."
  report_step "48f-oobe-welcome-experimental" "OK" "exe compilé+déposé (rendu visuel réel NON vérifié, nécessite aussi le flag first_logon actif pour être lancé)"
  return 0
}
