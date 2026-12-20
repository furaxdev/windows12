#!/usr/bin/env bash
# 48r-theme-pack-experimental.sh — dépose un vrai pack de thème Windows natif
# (assets/theme/Windows12.theme) référençant le fond d'écran, l'accent de couleur, le
# curseur et le son de démarrage déjà générés ailleurs dans ce projet — format texte
# natif Windows (.theme, supporté depuis Vista), aucun patch de binaire.
#
# Backlog docs/FEATURES.md #94 : "Pack de thème complet exportable/partageable
# (.deskthemepack)".
#
# ⚠️ Honnêteté : ce module dépose un VRAI `.theme` (déjà un format natif complet,
# installable en double-clic, exportable/partageable tel quel). Il ne produit PAS de
# `.deskthemepack` (conteneur Cabinet autour du .theme) : aucun outil de création de
# fichiers Cabinet n'est disponible dans cet environnement Linux (`lcab` absent, non
# installable ici) — plutôt que d'improviser un format de conteneur non vérifié, le
# `.theme` est livré seul, qui reste un format Windows complet et autonome (un
# `.deskthemepack` n'est qu'un `.theme` + ses fichiers référencés empaquetés pour le
# partage, pas un mécanisme différent).

module_48r_theme_pack_experimental() {
  log_step "48r-theme-pack-experimental : pack de thème Windows 12 exportable (EXPERIMENTAL)"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) déposerait Windows12.theme sur le Bureau public et dans le dossier Thèmes du profil Default"
    report_step "48r-theme-pack-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "${MOUNT_DIR:-}" ]]; then
    log_warn "\$MOUNT_DIR introuvable — étape SKIPPED."
    report_step "48r-theme-pack-experimental" "SKIPPED" "MOUNT_DIR absent"
    return 0
  fi

  local theme_src="$PROJECT_ROOT/assets/theme/Windows12.theme"
  if [[ ! -f "$theme_src" ]]; then
    log_warn "assets/theme/Windows12.theme introuvable — étape SKIPPED."
    report_step "48r-theme-pack-experimental" "SKIPPED" "fichier thème absent du dépôt"
    return 0
  fi

  local any=0

  local themes_dir="$MOUNT_DIR/Users/Default/AppData/Local/Microsoft/Windows/Themes"
  mkdir -p "$themes_dir"
  if cp "$theme_src" "$themes_dir/Windows12.theme"; then
    log_info "Thème déposé dans le profil Default (apparaît dans Paramètres > Personnalisation > Thèmes)."
    any=1
  fi

  local desktop_dir="$MOUNT_DIR/Users/Public/Desktop"
  if [[ -d "$desktop_dir" ]]; then
    cp "$theme_src" "$desktop_dir/Windows12.theme"
    log_info "Copie exportable déposée sur le Bureau public (Windows12.theme) — partageable tel quel."
    any=1
  fi

  if [[ "$any" -eq 1 ]]; then
    report_step "48r-theme-pack-experimental" "OK" ".theme déposé (profil Default + Bureau), pas de .deskthemepack (outil Cabinet indisponible ici)"
  else
    log_warn "Aucun dépôt n'a abouti — étape SKIPPED."
    report_step "48r-theme-pack-experimental" "SKIPPED" "aucun dossier cible disponible"
  fi
  return 0
}
