#!/usr/bin/env bash
# 48l-custom-cursor-experimental.sh — dépose notre curseur flèche "Windows 12" et
# l'active via le mécanisme NATIF `Control Panel\Cursors` (aucun patch de binaire
# signé, aucun pilote — exactement le même mécanisme qu'utilise tout pack de curseurs
# tiers légitime sous Windows).
#
# Forme reconstruite PIXEL PAR PIXEL à partir de Windows_12.1.mp4 (demande explicite
# FuraxDev, 20/12/2026 : "Regarde dans la vidéo a koi ressemble le curseur pr faire
# exactement pareil (au nanopixel près)") — voir builder/tools/gen_cursor.py pour la
# méthode exacte (frame à t=15.5s, zoom 12x NEAREST, silhouette identique au pointeur
# Windows standard, remplissage blanc plein + ombre portée douce au lieu du
# contour noir du curseur stock).
#
# ⚠️ Honnêteté : SEULE la forme "Arrow" (flèche normale) a été vérifiée contre la
# vidéo — les autres rôles de curseur (Main/Hand, I-beam, Attente...) ne sont PAS
# fournis, faute d'avoir pu les isoler clairement dans les frames disponibles. Ce
# module ne remplace donc QUE le rôle "Arrow" ; tous les autres curseurs restent ceux
# du thème Windows actif (comportement par défaut de `Control Panel\Cursors` :
# une valeur de rôle non définie n'est simplement pas modifiée).
#
# Opère sur $MOUNT_DIR (install.wim monté, module 30) : dépose le fichier dans
# Windows\Cursors\ (même dossier que les curseurs stock) et écrit la clé dans le profil
# Default (NTUSER.DAT, héritée par tout nouveau compte créé à l'OOBE) — même mécanisme
# que 46-theme.sh.

module_48l_custom_cursor_experimental() {
  log_step "48l-custom-cursor-experimental : curseur flèche \"Windows 12\" (EXPERIMENTAL)"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) déposerait furax-arrow.cur dans \$MOUNT_DIR/Windows/Cursors et écrirait la clé Control Panel\\Cursors\\Arrow"
    report_step "48l-custom-cursor-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "${MOUNT_DIR:-}" ]]; then
    log_warn "\$MOUNT_DIR introuvable — étape SKIPPED."
    report_step "48l-custom-cursor-experimental" "SKIPPED" "MOUNT_DIR absent"
    return 0
  fi

  local cursor_src="$PROJECT_ROOT/assets/cursors/furax-arrow.cur"
  if [[ ! -f "$cursor_src" ]]; then
    log_warn "assets/cursors/furax-arrow.cur introuvable — étape SKIPPED."
    report_step "48l-custom-cursor-experimental" "SKIPPED" "furax-arrow.cur absent du dépôt"
    return 0
  fi

  local cursors_dir="$MOUNT_DIR/Windows/Cursors"
  mkdir -p "$cursors_dir"
  if ! cp "$cursor_src" "$cursors_dir/furax-arrow.cur"; then
    log_error "Échec de la copie de furax-arrow.cur vers $cursors_dir."
    report_step "48l-custom-cursor-experimental" "FAILED" "copie échouée"
    return 1
  fi

  if [[ "${HIVEX_AVAILABLE:-0}" -ne 1 ]]; then
    log_warn "hivex indisponible — fichier déposé mais clé de registre non écrite (SKIPPED partiel)."
    report_step "48l-custom-cursor-experimental" "SKIPPED" "hivex indisponible, fichier déposé seul"
    return 0
  fi

  local ntuser_hive="$MOUNT_DIR/Users/Default/NTUSER.DAT"
  if [[ ! -f "$ntuser_hive" ]]; then
    log_warn "Ruche NTUSER.DAT du profil Default introuvable ($ntuser_hive) — fichier déposé mais clé non écrite."
    report_step "48l-custom-cursor-experimental" "SKIPPED" "ruche absente, fichier déposé seul"
    return 0
  fi

  local set_val="${HIVEX_PYTHON:-/usr/bin/python3.12} $BUILDER_DIR/tools/hivex_set_value.py"
  if ! $set_val "$ntuser_hive" 'Control Panel\Cursors' "Arrow" "string" 'C:\Windows\Cursors\furax-arrow.cur' \
       --create-keys >>"$LOG_FILE" 2>&1; then
    log_error "Échec de l'écriture de la clé Control Panel\\Cursors\\Arrow (voir $LOG_FILE)."
    report_step "48l-custom-cursor-experimental" "FAILED" "écriture registre échouée"
    return 1
  fi

  log_info "Curseur flèche \"Windows 12\" déposé (Windows\\Cursors\\furax-arrow.cur) et activé (Control Panel\\Cursors\\Arrow, profil Default)."
  report_step "48l-custom-cursor-experimental" "OK" "curseur Arrow déposé + activé, autres rôles non touchés (non vérifiés contre la vidéo)"
  return 0
}
