#!/usr/bin/env bash
# 48k-oobe-css-restyle-experimental.sh — restyle le VRAI OOBE Windows (pas notre app
# apps/oobe-welcome, le composant système Microsoft.Windows.CloudExperienceHost) en
# éditant directement sa feuille de style CSS.
#
# Investigation réelle (13/12/2026, demande explicite FuraxDev, "Aze") : contrairement à
# SystemSettings.exe (ressources .pri compilées, aucun raccourci texte clair), le VRAI
# OOBE est une appli web (HTML/CSS/JS) empaquetée en AppX système, trouvée dans
# install.wim à Windows/SystemApps/Microsoft.Windows.CloudExperienceHost_cw5n1h2txyewy/.
# Son fond d'écran et sa couleur d'accent sont dans un vrai fichier texte CSS
# (css/oobe-desktop.css) — éditable librement, SANS la contrainte de longueur des patchs
# PE (setup.exe) : un fichier texte n'a pas de table de ressources à offsets fixes.
#
# Patch appliqué (builder/tools/patch_oobe_css.py) : les 2 fonds unis #005a9e
# (body/.control-chrome-bar, html) -> un vrai dégradé CSS "Bleu nuit" -> "Violet"
# (mêmes teintes que apps/oobe-welcome/Screens/Personalize.cs, cohérent avec le
# "dégradé magenta/bleu" du concept vidéo) ; les 4 usages de l'accent #0078D4 (bouton
# principal, anneau de focus, barre de progression, lien au survol) -> la même teinte
# "Bleu nuit". Rendu RÉELLEMENT vérifié (13/12/2026) : rendu dans Chromium (Playwright,
# le vrai moteur de rendu HTML/CSS, pas une simulation) avec le fichier CSS patché
# chargé tel quel — dégradé + bouton accent corrects, 265 règles CSS reconnues sans
# erreur de syntaxe.
#
# ⚠️⚠️ RISQUE LE PLUS ÉLEVÉ DE TOUT CE PROJET — à lire avant d'activer ⚠️⚠️
# Le package Microsoft.Windows.CloudExperienceHost est un AppX SIGNÉ (AppxSignature.p7x
# présent) avec une table de hachage par bloc (AppxBlockMap.xml). Modifier
# css/oobe-desktop.css rend CES DEUX FICHIERS INCOHÉRENTS avec le contenu réel — et il
# est IMPOSSIBLE de produire une signature Microsoft valide pour remplacer l'ancienne
# (nécessiterait la clé privée de Microsoft, que nous n'avons évidemment pas). Ni
# AppxBlockMap.xml ni AppxSignature.p7x ne sont donc régénérés par ce module : ils
# restent tels quels, désormais signalés comme invalides pour quiconque les vérifierait.
#
# Conséquence honnêtement INCONNUE (aucun précédent établi trouvé, voir recherche du
# 13/12/2026) : si Windows applique un contrôle d'intégrité de paquet strict à CE
# composant précis au moment de son lancement pendant l'OOBE, l'écran pourrait refuser
# de s'afficher ou l'installation rester bloquée à cette étape — contrairement à
# `apps/settings`/`apps/oobe-welcome` (nos propres apps, un échec n'y bloque jamais
# l'installation), un échec ICI intervient DURANT l'installation Windows elle-même, à
# une étape obligatoire. À tester UNIQUEMENT sur un instantané de VM jetable, jamais sur
# une installation réelle en cours ni sur du matériel physique.
#
# Opère sur $MOUNT_DIR (install.wim doit être monté — module 30).

module_48k_oobe_css_restyle_experimental() {
  log_step "48k-oobe-css-restyle-experimental : restyle du vrai OOBE (CSS, EXPERIMENTAL, risque le plus élevé du projet)"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) patcherait le CSS de Microsoft.Windows.CloudExperienceHost dans \$MOUNT_DIR"
    report_step "48k-oobe-css-restyle-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "${MOUNT_DIR:-}" ]]; then
    log_warn "\$MOUNT_DIR introuvable — étape SKIPPED."
    report_step "48k-oobe-css-restyle-experimental" "SKIPPED" "MOUNT_DIR absent"
    return 0
  fi

  local pkg_dir
  pkg_dir=$(find "$MOUNT_DIR/Windows/SystemApps" -maxdepth 1 -iname "Microsoft.Windows.CloudExperienceHost_*" 2>/dev/null | head -1)

  if [[ -z "$pkg_dir" || ! -d "$pkg_dir" ]]; then
    log_warn "Paquet Microsoft.Windows.CloudExperienceHost introuvable — étape SKIPPED."
    report_step "48k-oobe-css-restyle-experimental" "SKIPPED" "paquet CloudExperienceHost absent"
    return 0
  fi

  local css_file="$pkg_dir/css/oobe-desktop.css"
  if [[ ! -f "$css_file" ]]; then
    log_warn "css/oobe-desktop.css introuvable dans le paquet — étape SKIPPED."
    report_step "48k-oobe-css-restyle-experimental" "SKIPPED" "oobe-desktop.css absent"
    return 0
  fi

  if ! python3 "$BUILDER_DIR/tools/patch_oobe_css.py" "$css_file" "$css_file.restyled" >>"$LOG_FILE" 2>&1; then
    log_error "Échec du patch CSS (voir $LOG_FILE)."
    report_step "48k-oobe-css-restyle-experimental" "FAILED" "patch CSS échoué"
    return 1
  fi
  mv -f "$css_file.restyled" "$css_file"

  log_warn "css/oobe-desktop.css restylé — AppxBlockMap.xml et AppxSignature.p7x de ce paquet sont désormais INCOHÉRENTS avec son contenu réel (impossible à corriger sans la clé privée Microsoft). Conséquence au boot réellement INCONNUE (aucun précédent établi) — à tester UNIQUEMENT sur un instantané de VM jetable."
  report_step "48k-oobe-css-restyle-experimental" "OK" "CSS restylé, AppxBlockMap/signature désormais incohérents (assumé), conséquence au boot INCONNUE"
  return 0
}
