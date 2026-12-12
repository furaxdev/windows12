#!/usr/bin/env bash
# 48g-emoji-font-experimental.sh — remplace la police d'emojis système (Segoe UI Emoji) par
# Noto Color Emoji (Google, licence SIL Open Font License 1.1 — libre, redistribution et
# modification autorisées), variante "WindowsCompatible" officielle du projet noto-emoji.
#
# Demande explicite de FuraxDev (12/12/2026) : après une tentative de créer nos propres
# emojis de zéro (abandonnée — voir historique, bute sur un format CBDT/CBLC complexe à
# valider sans vrai Windows pour tester), "mes les emojis google" — utiliser une vraie
# police existante, déjà éprouvée en production par Google sur des milliards d'appareils,
# plutôt que d'en fabriquer une nous-même à partir de zéro.
#
# Mécanisme (standard, documenté, pas un patch) :
# - Dépose assets/fonts/NotoColorEmoji.ttf dans Windows\Fonts\
# - Enregistre la police : HKLM\...\Fonts\"Noto Color Emoji (TrueType)" = "NotoColorEmoji.ttf"
# - Substitution : HKLM\...\FontSubstitutes\"Segoe UI Emoji" = "Noto Color Emoji" — clé de
#   policy standard Windows (mécanisme de substitution de police documenté par Microsoft),
#   qui redirige toute application demandant "Segoe UI Emoji" vers notre police à la place.
#   La vraie Segoe UI Emoji reste intacte sur le disque, juste non utilisée par défaut —
#   réversible en supprimant cette seule valeur de registre.
#
# ⚠️ Honnêteté : le fichier de police a été vérifié réellement dans ce sandbox (chargement
# via FreeType/freetype-py, cmap/glyph lookup/strike bitmap tous confirmés fonctionnels ;
# le rendu couleur final nécessite une libfreetype compilée avec le support PNG — absent du
# binaire fourni par freetype-py, présent dans la libfreetype système de ce sandbox,
# confirmé en forçant son chargement : rendu réel de 4 emojis couleur obtenu et inspecté
# visuellement). Dépôt + écriture registre suivent le même mécanisme hivex que les autres
# modules (vérifié par relecture dans un WIM généré). Le RENDU RÉEL dans un Windows démarré
# (l'app qui demande "Segoe UI Emoji" obtient-elle vraiment notre police ?) reste
# `UNCONFIRMED` — pas de boot Windows complet possible dans cet environnement.

module_48g_emoji_font_experimental() {
  log_step "48g-emoji-font-experimental : remplacement de la police d'emojis par Noto Color Emoji (EXPERIMENTAL)"

  local font_src="$PROJECT_ROOT/assets/fonts/NotoColorEmoji.ttf"
  local fonts_dest_dir="$MOUNT_DIR/Windows/Fonts"
  local software_hive="$MOUNT_DIR/Windows/System32/config/SOFTWARE"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) copierait $font_src -> $fonts_dest_dir/NotoColorEmoji.ttf"
    log_info "(dry-run) écrirait Fonts + FontSubstitutes dans $software_hive"
    report_step "48g-emoji-font-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -f "$font_src" ]]; then
    log_warn "Police source introuvable : $font_src — étape SKIPPED."
    report_step "48g-emoji-font-experimental" "SKIPPED" "police source absente"
    return 0
  fi
  if [[ ! -d "$fonts_dest_dir" ]]; then
    log_warn "Dossier Windows\\Fonts introuvable ($fonts_dest_dir) — étape SKIPPED."
    report_step "48g-emoji-font-experimental" "SKIPPED" "dossier Fonts absent"
    return 0
  fi

  cp "$font_src" "$fonts_dest_dir/NotoColorEmoji.ttf"
  log_info "Police déposée : C:\\Windows\\Fonts\\NotoColorEmoji.ttf"

  if [[ "${HIVEX_AVAILABLE:-0}" -ne 1 ]]; then
    log_warn "hivex indisponible — police déposée mais enregistrement/substitution SKIPPED."
    report_step "48g-emoji-font-experimental" "PARTIAL" "police déposée, registre SKIPPED (hivex indisponible)"
    return 0
  fi
  if [[ ! -f "$software_hive" ]]; then
    log_warn "Ruche SOFTWARE introuvable ($software_hive) — enregistrement/substitution SKIPPED."
    report_step "48g-emoji-font-experimental" "PARTIAL" "police déposée, ruche SOFTWARE absente"
    return 0
  fi

  local set_val="${HIVEX_PYTHON:-/usr/bin/python3.12} $BUILDER_DIR/tools/hivex_set_value.py"
  local ok=1
  $set_val "$software_hive" 'Microsoft\Windows NT\CurrentVersion\Fonts' "Noto Color Emoji (TrueType)" "string" \
    "NotoColorEmoji.ttf" --create-keys >>"$LOG_FILE" 2>&1 || ok=0
  $set_val "$software_hive" 'Microsoft\Windows NT\CurrentVersion\FontSubstitutes' "Segoe UI Emoji" "string" \
    "Noto Color Emoji" --create-keys >>"$LOG_FILE" 2>&1 || ok=0

  if [[ "$ok" -eq 1 ]]; then
    log_info "Police enregistrée + substitution Segoe UI Emoji -> Noto Color Emoji écrite."
    report_step "48g-emoji-font-experimental" "OK" "police déposée + registre écrit (rendu réel UNCONFIRMED, vérifiée via FreeType dans ce sandbox)"
  else
    log_warn "Police déposée mais échec partiel de l'écriture registre (voir $LOG_FILE)."
    report_step "48g-emoji-font-experimental" "PARTIAL" "police déposée, registre FAILED"
  fi
  return 0
}
