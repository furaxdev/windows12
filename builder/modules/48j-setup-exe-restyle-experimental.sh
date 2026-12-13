#!/usr/bin/env bash
# 48j-setup-exe-restyle-experimental.sh — restyle quelques chaines visibles du VRAI
# setup.exe de l'ISO (bootstrapper d'installation Windows) et de sa ressource localisée
# fr-FR (sources/fr-FR/Setup.exe.mui), en préservant la longueur UTF-16 exacte de chaque
# chaine (même principe que winstring_patch.py / le labo de debranding "aggressive").
#
# Investigation réelle (13/12/2026, demande explicite FuraxDev, "Aze") : setup.exe
# (sources/setup.exe, 345 624 octets) contient une vraie table RT_STRING Win32 classique
# (STRINGTABLE), vérifiée via pefile. 5 chaines visibles en usage normal (hors messages
# d'erreur, volontairement exclus) ont été identifiées et remplacées par des équivalents de
# MÊME longueur UTF-16 : "Please wait"/"Setup is copying temporary files"/
# "Setup is starting"/"Install Windows" (x2, IDs 400-402, 502, 550).
#
# Constat IMPORTANT (même date) : l'ISO étant fr-fr, Windows charge en PRIORITÉ la
# ressource localisée sources/fr-FR/Setup.exe.mui pour le texte réellement affiché — pas
# la table neutre de setup.exe lui-même. Patcher uniquement setup.exe n'aurait donc eu
# AUCUN effet visible sur cette image. Le fichier .mui a été inspecté séparément : sa
# table RT_STRING n'est PAS une STRINGTABLE "pure" (mélange de métadonnées binaires et de
# texte, confirmé en tentant un parsing par bloc qui produit un résultat illisible) — on
# ne modélise donc pas sa structure : on cherche directement la séquence d'octets
# UTF-16LE exacte de chaque chaine française connue (lue dans un dump brut) et on la
# remplace par une chaine de MÊME longueur. 4 chaines (une en double occurrence) patchées
# ainsi dans Setup.exe.mui.
#
# Signatures : sources/setup.exe porte une signature Authenticode Microsoft réelle
# (vérifié osslsigncode) — invalidée par ce patch, risque assumé, identique au labo de
# debranding. sources/fr-FR/Setup.exe.mui N'EST PAS signé (vérifié osslsigncode, "No
# signature found" déjà sur l'original) — aucune invalidation de signature pour ce
# fichier précis.
#
# Opère directement sur $EXTRACT_DIR (racine de l'ISO extraite par le module 10, fichiers
# en clair, PAS dans install.wim) — ne nécessite donc PAS que install.wim soit monté.
#
# ⚠️ EXPERIMENTAL, désactivé par défaut dans tous les profils. Rendu réel au boot
# (affichage effectif du texte modifié pendant l'installation) `UNCONFIRMED` — pas de
# boot Windows complet jusqu'à l'écran concerné possible dans cet environnement de
# développement à ce jour. Voir docs/FEATURES.md.

module_48j_setup_exe_restyle_experimental() {
  log_step "48j-setup-exe-restyle-experimental : restyle de setup.exe + Setup.exe.mui (EXPERIMENTAL, signature invalidée sur setup.exe)"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) patcherait \$EXTRACT_DIR/sources/setup.exe et \$EXTRACT_DIR/sources/fr-FR/Setup.exe.mui"
    report_step "48j-setup-exe-restyle-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "${EXTRACT_DIR:-}" ]]; then
    log_warn "\$EXTRACT_DIR introuvable — étape SKIPPED."
    report_step "48j-setup-exe-restyle-experimental" "SKIPPED" "EXTRACT_DIR absent"
    return 0
  fi

  local setup_exe="$EXTRACT_DIR/sources/setup.exe"
  local setup_mui="$EXTRACT_DIR/sources/fr-FR/Setup.exe.mui"
  # python3 (pas HIVEX_PYTHON/python3.12) : ces deux outils n'ont besoin ni de hivex ni de
  # PIL, seulement de pefile (installé sous python3, absent de python3.12 dans cet
  # environnement — vérifié le 13/12/2026 après un échec réel en test).
  local py="python3"

  if [[ ! -f "$setup_exe" ]]; then
    log_warn "sources/setup.exe introuvable — étape SKIPPED."
    report_step "48j-setup-exe-restyle-experimental" "SKIPPED" "sources/setup.exe absent"
    return 0
  fi

  local patched_any=0

  if ! "$py" "$BUILDER_DIR/tools/patch_setup_strings.py" "$setup_exe" "$setup_exe.restyled" >>"$LOG_FILE" 2>&1; then
    log_error "Échec du patch de sources/setup.exe (voir $LOG_FILE)."
    report_step "48j-setup-exe-restyle-experimental" "FAILED" "patch setup.exe échoué"
    return 1
  fi
  mv -f "$setup_exe.restyled" "$setup_exe"
  patched_any=1
  log_info "sources/setup.exe restylé (5 chaines, longueur UTF-16 préservée, signature Authenticode invalidée — assumé)."

  if [[ -f "$setup_mui" ]]; then
    if ! "$py" "$BUILDER_DIR/tools/patch_setup_mui_strings.py" "$setup_mui" "$setup_mui.restyled" >>"$LOG_FILE" 2>&1; then
      log_error "Échec du patch de sources/fr-FR/Setup.exe.mui (voir $LOG_FILE)."
      report_step "48j-setup-exe-restyle-experimental" "FAILED" "patch Setup.exe.mui échoué"
      return 1
    fi
    mv -f "$setup_mui.restyled" "$setup_mui"
    log_info "sources/fr-FR/Setup.exe.mui restylé (4 chaines françaises, longueur préservée, non signé à l'origine)."
  else
    log_warn "sources/fr-FR/Setup.exe.mui introuvable (image non fr-fr ?) — seul setup.exe a été restylé."
  fi

  report_step "48j-setup-exe-restyle-experimental" "OK" "setup.exe + Setup.exe.mui restylés, signature setup.exe invalidée (assumé), rendu réel au boot UNCONFIRMED"
  return 0
}
