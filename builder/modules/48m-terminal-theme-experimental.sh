#!/usr/bin/env bash
# 48m-terminal-theme-experimental.sh — dépose un thème "Windows 12" (schéma de couleurs
# Bleu nuit/Violet/Magenta/Turquoise, mêmes teintes que partout ailleurs dans le projet)
# pour Windows Terminal, via son vrai fichier settings.json — mécanisme natif, aucun
# patch de binaire.
#
# Backlog docs/FEATURES.md #40 : "Terminal Windows pré-configuré avec thème (couleurs,
# police)".
#
# ⚠️ Honnêteté : Windows Terminal est une app empaquetée (MSIX/AppX), son dossier
# LocalState (`%LOCALAPPDATA%\Packages\Microsoft.WindowsTerminal_8wekyb3d8bbwe\
# LocalState\`) est normalement créé avec des ACL spécifiques à son AppContainer lors du
# premier lancement réel de l'app. Déposer settings.json à l'avance dans le profil
# Default (jamais lancé l'app) peut fonctionner (Terminal lit le fichier s'il existe au
# lieu d'en générer un par défaut) OU être ignoré/régénéré si Windows recrée le dossier
# avec des ACL qui ne correspondent pas à ce qu'on a déposé à la main — aucun précédent
# établi trouvé pour ce cas précis. Risque faible (settings.json un fichier texte, pas un
# composant signé) mais rendu réel non garanti, documenté comme tel.

module_48m_terminal_theme_experimental() {
  log_step "48m-terminal-theme-experimental : thème Windows Terminal (EXPERIMENTAL)"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) déposerait settings.json dans le profil Default (Packages\\Microsoft.WindowsTerminal_8wekyb3d8bbwe)"
    report_step "48m-terminal-theme-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "${MOUNT_DIR:-}" ]]; then
    log_warn "\$MOUNT_DIR introuvable — étape SKIPPED."
    report_step "48m-terminal-theme-experimental" "SKIPPED" "MOUNT_DIR absent"
    return 0
  fi

  local settings_src="$PROJECT_ROOT/assets/terminal/settings.json"
  if [[ ! -f "$settings_src" ]]; then
    log_warn "assets/terminal/settings.json introuvable — étape SKIPPED."
    report_step "48m-terminal-theme-experimental" "SKIPPED" "settings.json absent du dépôt"
    return 0
  fi

  if ! python3 -c "import json,sys; json.load(open(sys.argv[1]))" "$settings_src" 2>>"$LOG_FILE"; then
    log_error "assets/terminal/settings.json n'est pas un JSON valide — étape FAILED."
    report_step "48m-terminal-theme-experimental" "FAILED" "JSON invalide"
    return 1
  fi

  local target_dir="$MOUNT_DIR/Users/Default/AppData/Local/Packages/Microsoft.WindowsTerminal_8wekyb3d8bbwe/LocalState"
  mkdir -p "$target_dir"
  if ! cp "$settings_src" "$target_dir/settings.json"; then
    log_error "Échec de la copie de settings.json vers $target_dir."
    report_step "48m-terminal-theme-experimental" "FAILED" "copie échouée"
    return 1
  fi

  log_info "Thème Windows Terminal déposé (settings.json, profil Default) — rendu réel au premier lancement UNCONFIRMED (ACL AppContainer non recréées par ce dépôt manuel)."
  report_step "48m-terminal-theme-experimental" "OK" "settings.json déposé, rendu réel UNCONFIRMED (ACL AppContainer)"
  return 0
}
