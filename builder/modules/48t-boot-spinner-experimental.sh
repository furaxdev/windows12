#!/usr/bin/env bash
# 48t-boot-spinner-experimental.sh — redessine l'animation du spinner de boot Windows
# (le "truc qui s'affiche après le reboot du setup", demande explicite FuraxDev,
# 20/12/2026 : "Ya le splash boot personnalisé...").
#
# Découverte réelle (pas supposée) via web search + inspection directe du vrai
# install.wim de l'ISO : l'animation de points qui tournent au démarrage de Windows
# N'EST PAS un bitmap ni du code compilé — elle est stockée comme 241 GLYPHES de police
# (U+E052 à U+E176, zone Private Use Area) dans Windows/Boot/Fonts/segoe_slboot*.ttf
# ("Segoe Boot Semilight"), chaque glyphe étant une frame de l'animation (ses contours
# étant des points ronds). Confirmé visuellement en rendant les contours réels.
#
# Ce module patche donc une VRAIE police avec un outil vérifié (fontTools, pas du
# reverse engineering à l'aveugle de code machine) plutôt que de patcher le code du
# boot manager (refusé explicitement : aucune technique fiable pour ça ici, voir
# docs/FEATURES.md).
#
# ⚠️ RÈGLE ZÉRO-FICHIER-MICROSOFT : segoe_slboot*.ttf appartient à Microsoft (copyright
# visible dans les métadonnées). Le patch se fait donc ICI, pendant le build, sur la
# police extraite du WIM DE L'UTILISATEUR (sa propre ISO sous licence) — jamais une
# copie committée dans ce dépôt. builder/tools/gen_boot_spinner_font.py (le seul fichier
# committé) ne contient aucun octet Microsoft, juste la logique de transformation.
#
# Ce que fait le patch : remplace chaque contour de chaque glyphe d'animation (U+E052 à
# U+E176) par un "carré arrondi" de la MÊME boîte englobante que l'original — mêmes
# positions/tailles d'animation, seule la silhouette du point change (cf. l'esthétique
# "carte verre" déjà établie du projet : curseur, icônes). cmap, hmtx (largeurs
# d'avance), et tous les glyphes de texte normal restent inchangés à l'octet près
# (vérifié par comparaison directe avant/après).
#
# ⚠️ Honnêteté : la table DSIG (signature interne à la police) devient incohérente avec
# le nouveau contenu — elle n'est pas recalculée (OpenType ne fournit pas de clé privée
# Microsoft pour ça, same limite que pour les signatures Authenticode ailleurs dans le
# projet). Si le moteur de rendu de police du boot vérifie strictement cette signature,
# le pire cas est un repli sur une police de secours (pas un blocage du boot — cmap et
# hmtx inchangés, la police reste structurellement valide). Rendu réel au boot
# `UNCONFIRMED` — à tester en VM.
#
# Patche les 4 variantes (segoe_slboot.ttf, segoen_slboot.ttf, et leurs _EX) car on ne
# sait pas laquelle le boot choisit réellement selon la résolution/locale — cohérence
# par prudence plutôt que de deviner laquelle est "la bonne".

module_48t_boot_spinner_experimental() {
  log_step "48t-boot-spinner-experimental : redessine l'animation du spinner de boot (EXPERIMENTAL)"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) patcherait Windows/Boot/Fonts/{segoe_slboot,segoen_slboot}{,_EX}.ttf dans \$MOUNT_DIR via gen_boot_spinner_font.py"
    report_step "48t-boot-spinner-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "${MOUNT_DIR:-}" ]]; then
    log_warn "\$MOUNT_DIR introuvable — étape SKIPPED."
    report_step "48t-boot-spinner-experimental" "SKIPPED" "MOUNT_DIR absent"
    return 0
  fi

  local python_bin="${HIVEX_PYTHON:-python3}"
  if ! "$python_bin" -c "import fontTools" >/dev/null 2>&1; then
    log_warn "Module Python fontTools indisponible — étape SKIPPED (aucune police modifiée)."
    report_step "48t-boot-spinner-experimental" "SKIPPED" "fontTools indisponible"
    return 0
  fi

  local patched=0
  local skipped=0
  local font_rel
  for font_rel in "Windows/Boot/Fonts/segoe_slboot.ttf" \
                  "Windows/Boot/Fonts/segoen_slboot.ttf" \
                  "Windows/Boot/Fonts_EX/segoe_slboot_EX.ttf" \
                  "Windows/Boot/Fonts_EX/segoen_slboot_EX.ttf"; do
    local font_path="$MOUNT_DIR/$font_rel"
    if [[ ! -f "$font_path" ]]; then
      log_warn "Police absente de l'image : $font_rel — ignorée."
      skipped=$((skipped + 1))
      continue
    fi
    local tmp_out
    tmp_out="$(mktemp "${font_path}.XXXXXX")"
    if "$python_bin" -I "$BUILDER_DIR/tools/gen_boot_spinner_font.py" "$font_path" "$tmp_out" >>"$LOG_FILE" 2>&1; then
      mv "$tmp_out" "$font_path"
      log_info "Police patchée : $font_rel"
      patched=$((patched + 1))
    else
      log_warn "Échec du patch de $font_rel (voir $LOG_FILE) — fichier original conservé."
      rm -f "$tmp_out"
      skipped=$((skipped + 1))
    fi
  done

  if [[ "$patched" -eq 0 ]]; then
    report_step "48t-boot-spinner-experimental" "SKIPPED" "aucune police patchée ($skipped absente(s)/échec)"
    return 0
  fi

  report_step "48t-boot-spinner-experimental" "OK" "$patched police(s) patchée(s), $skipped ignorée(s) — rendu réel au boot UNCONFIRMED"
  return 0
}
