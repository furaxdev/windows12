#!/usr/bin/env bash
# 48h-font-family-experimental.sh — dépose deux polices système alternatives (Inter et
# Manrope, Google Fonts, licence SIL Open Font License 1.1 — libre) dans Windows\Fonts et
# les enregistre, SANS les activer par défaut (Segoe UI reste la police stock tant que
# l'utilisateur ne choisit pas explicitement une alternative).
#
# Backlog #89 ("Police système alternative (si lisibilité confirmée)") — jusqu'ici
# `PLANNED` à cause du risque de casse d'UI si imposée globalement sans contrôle. Implémenté
# ici avec ce risque mitigé : la police n'est que DÉPOSÉE+ENREGISTRÉE par ce module (aucun
# effet visuel par défaut) ; le VRAI changement (substitution de "Segoe UI") se fait en live,
# volontairement, via le nouveau contrôle "Police d'écriture" de l'écran Personalize
# d'apps/oobe-welcome (voir Native/NativeMethods.cs, SetSystemFontSubstitute) — réversible
# en un clic ("Segoe UI (par défaut)" supprime la substitution).
#
# Mécanisme (standard, documenté, pas un patch) :
# - Dépose Inter.ttf / Manrope.ttf dans Windows\Fonts
# - Enregistre chacune : HKLM\...\Fonts\"Inter (TrueType)" = "Inter.ttf", idem Manrope
# - PAS de FontSubstitutes écrit ici (volontairement laissé à l'écran Personalize, en live)
#
# ⚠️ Honnêteté : les deux fichiers de police ont été vérifiés réellement dans ce sandbox
# (chargement + rendu de texte via FreeType/Pillow, résultat inspecté visuellement). Dépôt +
# enregistrement registre suivent le même mécanisme hivex que les autres modules (vérifié
# par relecture dans un WIM généré). Le RENDU RÉEL dans un Windows démarré reste
# `UNCONFIRMED` — pas de boot Windows complet possible dans cet environnement.

module_48h_font_family_experimental() {
  log_step "48h-font-family-experimental : dépôt des polices alternatives Inter/Manrope (EXPERIMENTAL)"

  local fonts_src_dir="$PROJECT_ROOT/assets/fonts"
  local fonts_dest_dir="$MOUNT_DIR/Windows/Fonts"
  local software_hive="$MOUNT_DIR/Windows/System32/config/SOFTWARE"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) copierait Inter.ttf/Manrope.ttf -> $fonts_dest_dir"
    log_info "(dry-run) écrirait les entrées Fonts dans $software_hive"
    report_step "48h-font-family-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -f "$fonts_src_dir/Inter.ttf" || ! -f "$fonts_src_dir/Manrope.ttf" ]]; then
    log_warn "Polices source introuvables dans $fonts_src_dir — étape SKIPPED."
    report_step "48h-font-family-experimental" "SKIPPED" "polices source absentes"
    return 0
  fi
  if [[ ! -d "$fonts_dest_dir" ]]; then
    log_warn "Dossier Windows\\Fonts introuvable ($fonts_dest_dir) — étape SKIPPED."
    report_step "48h-font-family-experimental" "SKIPPED" "dossier Fonts absent"
    return 0
  fi

  cp "$fonts_src_dir/Inter.ttf" "$fonts_dest_dir/Inter.ttf"
  cp "$fonts_src_dir/Manrope.ttf" "$fonts_dest_dir/Manrope.ttf"
  log_info "Polices déposées : C:\\Windows\\Fonts\\Inter.ttf, C:\\Windows\\Fonts\\Manrope.ttf"

  if [[ "${HIVEX_AVAILABLE:-0}" -ne 1 ]]; then
    log_warn "hivex indisponible — polices déposées mais enregistrement SKIPPED."
    report_step "48h-font-family-experimental" "PARTIAL" "polices déposées, registre SKIPPED (hivex indisponible)"
    return 0
  fi
  if [[ ! -f "$software_hive" ]]; then
    log_warn "Ruche SOFTWARE introuvable ($software_hive) — enregistrement SKIPPED."
    report_step "48h-font-family-experimental" "PARTIAL" "polices déposées, ruche SOFTWARE absente"
    return 0
  fi

  local set_val="${HIVEX_PYTHON:-/usr/bin/python3.12} $BUILDER_DIR/tools/hivex_set_value.py"
  local ok=1
  $set_val "$software_hive" 'Microsoft\Windows NT\CurrentVersion\Fonts' "Inter (TrueType)" "string" \
    "Inter.ttf" --create-keys >>"$LOG_FILE" 2>&1 || ok=0
  $set_val "$software_hive" 'Microsoft\Windows NT\CurrentVersion\Fonts' "Manrope (TrueType)" "string" \
    "Manrope.ttf" --create-keys >>"$LOG_FILE" 2>&1 || ok=0

  if [[ "$ok" -eq 1 ]]; then
    log_info "Polices enregistrées (aucune substitution activée par défaut — voir l'écran Personalize)."
    report_step "48h-font-family-experimental" "OK" "polices déposées + enregistrées (substitution laissée à l'utilisateur, rendu réel UNCONFIRMED)"
  else
    log_warn "Polices déposées mais échec partiel de l'écriture registre (voir $LOG_FILE)."
    report_step "48h-font-family-experimental" "PARTIAL" "polices déposées, registre FAILED"
  fi
  return 0
}
