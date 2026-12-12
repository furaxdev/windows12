#!/usr/bin/env bash
# 48e-browser-identity-experimental.sh — dépose l'extension "Furax Windows 12 - Identité
# navigateur" (apps/furax-browser-identity/extension/), qui annonce "Windows 12" aux sites
# web (User-Agent + Client Hints) au lieu de "Windows NT 10.0" (même Windows 11 réel
# s'annonce ainsi : aucune version NT 11/12 n'existe côté noyau Windows).
#
# Demande explicite de FuraxDev (12/12/2026) : "Add un truc pr modifier les infos du
# navigateur" -> précisé ensuite : User-Agent + infos système affichées dans le navigateur,
# pour Edge (préinstallé) et Chrome/Firefox si l'utilisateur les installe lui-même.
#
# ⚠️ Honnêteté sur ce qui est RÉELLEMENT vérifié vs ce qui ne l'est PAS :
# - La LOGIQUE de l'extension (content script en "world":"MAIN" qui réécrit
#   navigator.userAgent/appVersion/userAgentData, + règle declarativeNetRequest qui
#   réécrit l'en-tête HTTP User-Agent) a été testée pour de vrai dans ce sandbox avec le
#   vrai binaire Chromium préinstallé (/opt/pw-browsers/chromium, via Playwright) : les 4
#   signaux (navigator.userAgent, navigator.appVersion, en-tête HTTP reçu par un serveur de
#   test local, et navigator.userAgentData.platform/platformVersion) rapportent bien
#   "Windows 12" après injection — PAS une supposition, un test réel avec un serveur HTTP
#   local qui affiche ce qu'il reçoit.
# - L'INSTALLATION reste volontairement MANUELLE (un seul clic) : forcer l'installation
#   automatique et silencieuse d'une extension dans Edge/Chrome nécessite de la packager en
#   .crx signé (format CRX3 : conteneur protobuf + signature RSA) puis de la référencer via
#   la policy HKLM\...\Edge\ExtensionSettings (force_installed). Recréer ce format de zéro
#   sans pouvoir le vérifier dans un vrai Edge/Chrome démarré ferait courir un risque réel
#   de produire un paquet subtilement invalide qui semblerait fonctionner ici mais
#   échouerait silencieusement au boot — exactement le genre de "ça marche sans doute" que
#   ce projet refuse. Choix fait : déposer l'extension prête à l'emploi + activer
#   explicitement le Mode développeur (policy standard), et documenter le seul clic restant
#   ("Charger l'extension non empaquetée") plutôt que de prétendre un déploiement 100%
#   automatique non vérifiable.
#
# Flag de profil `browser_identity_experimental`, désactivé par défaut partout (même
# pattern que `taskbar_floating_pill_experimental`/`cortana_experimental`).

module_48e_browser_identity_experimental() {
  log_step "48e-browser-identity-experimental : extension User-Agent/Client Hints 'Windows 12' (EXPERIMENTAL)"

  local ext_src_dir="$PROJECT_ROOT/apps/furax-browser-identity/extension"
  local dest_dir="$MOUNT_DIR/FuraxWindows12/browser-extension"
  local software_hive="$MOUNT_DIR/Windows/System32/config/SOFTWARE"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) copierait $ext_src_dir -> $dest_dir"
    log_info "(dry-run) écrirait Policies\\Microsoft\\Edge\\ExtensionDeveloperModeAllowed=1 (+ équivalent Google\\Chrome) dans $software_hive"
    report_step "48e-browser-identity-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "$ext_src_dir" ]]; then
    log_warn "Dossier source introuvable : $ext_src_dir — étape SKIPPED."
    report_step "48e-browser-identity-experimental" "SKIPPED" "source absente"
    return 0
  fi

  mkdir -p "$dest_dir"
  cp "$ext_src_dir"/*.json "$ext_src_dir"/*.js "$dest_dir/"

  cat > "$dest_dir/LISEZ-MOI.txt" <<'EOF'
Furax Windows 12 - Identité navigateur
=======================================

Cette extension réécrit le User-Agent et les infos système (Client Hints)
que votre navigateur annonce aux sites web, pour afficher "Windows 12" au
lieu de "Windows NT 10.0" (même le vrai Windows 11 s'annonce ainsi — aucune
version NT 11/12 n'existe côté noyau Windows).

Installation (1 seule fois, 30 secondes) :
1. Ouvrez edge://extensions (ou chrome://extensions sur Chrome)
2. Activez "Mode développeur" en haut à droite
3. Cliquez "Charger l'extension non empaquetée"
4. Sélectionnez ce dossier (C:\FuraxWindows12\browser-extension)

Le Mode développeur a déjà été autorisé par policy pour ce build (certaines
entreprises le bloquent par défaut) — il ne reste que ces 4 clics.
EOF

  log_info "Extension déposée : C:\\FuraxWindows12\\browser-extension\\ (installation manuelle, voir LISEZ-MOI.txt)."

  if [[ "${HIVEX_AVAILABLE:-0}" -ne 1 ]]; then
    log_warn "hivex indisponible — extension déposée mais policy Mode développeur SKIPPED."
    report_step "48e-browser-identity-experimental" "PARTIAL" "extension déposée, policy SKIPPED (hivex indisponible)"
    return 0
  fi
  if [[ ! -f "$software_hive" ]]; then
    log_warn "Ruche SOFTWARE introuvable ($software_hive) — policy Mode développeur SKIPPED."
    report_step "48e-browser-identity-experimental" "PARTIAL" "extension déposée, ruche SOFTWARE absente"
    return 0
  fi

  local set_val="${HIVEX_PYTHON:-/usr/bin/python3.12} $BUILDER_DIR/tools/hivex_set_value.py"
  local ok=1
  $set_val "$software_hive" 'Policies\Microsoft\Edge' "ExtensionDeveloperModeAllowed" "dword" "1" \
    --create-keys >>"$LOG_FILE" 2>&1 || ok=0
  $set_val "$software_hive" 'Policies\Google\Chrome' "ExtensionDeveloperModeAllowed" "dword" "1" \
    --create-keys >>"$LOG_FILE" 2>&1 || true  # best-effort, Chrome n'est pas préinstallé

  if [[ "$ok" -eq 1 ]]; then
    log_info "Policy écrite : Mode développeur Edge autorisé (ExtensionDeveloperModeAllowed=1)."
    report_step "48e-browser-identity-experimental" "OK" "extension déposée (logique testée réellement sous Chromium) + policy Edge écrite ; installation reste MANUELLE (1 clic), aucun CRX signé/force-install tenté par prudence"
  else
    log_warn "Extension déposée mais échec de l'écriture de la policy Edge (voir $LOG_FILE)."
    report_step "48e-browser-identity-experimental" "PARTIAL" "extension déposée, policy Edge FAILED"
  fi
  return 0
}
