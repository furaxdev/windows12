#!/usr/bin/env bash
# 48u-boot-animation-experimental.sh — animation de boot « Windows 12 » (logo + spinner).
#
# Demande explicite FuraxDev (21/12/2026) : « Je veux exactement cette animation »
# → les frames extraites de la vidéo concept (video/frames/logo + video/frames/spinner)
# sont composées en une séquence BMP et posées, avec HackBGRT animé (fork MIT), dans
# C:\Windows12\boot-animation\ ; FirstLogon.ps1 lance son installation au 1er login.
#
# Mécanisme (standard, documenté — voir assets/boot-animation/README.md) :
#   - setup.exe (HackBGRT animé) copie son loader sur l'ESP (\EFI\HackBGRT\) et crée une
#     entrée de boot (bcdedit) → au démarrage, \EFI\HackBGRT\loader.efi s'exécute avant
#     bootmgfw.efi, affiche les frames (GOP Blt), remplace l'image de la BGRT (table ACPI
#     prévue pour le logo de boot) puis chaîne vers le vrai bootmgfw.efi.
#   - Aucun patch du noyau, aucun driver, aucune dissimulation.
#
# ⚠️ Rendu réel au boot : UNCONFIRMED (pas de boot Windows dans cet environnement de dev).
# À tester dans une VM UEFI JETABLE, Secure Boot désactivé (ou shim approuvé au 1er reboot).
# `setup.exe batch uninstall` retire l'entrée + le dossier.
#
# ⚠️ Zéro fichier Microsoft : les assets HackBGRT (MIT) sont committés dans
# assets/boot-animation/hackbgrt/ ; les frames sont générées au build depuis
# video/frames/ (frames de la vidéo concept) par builder/tools/gen_boot_animation_frames.py.

module_48u_boot_animation_experimental() {
  log_step "48u-boot-animation-experimental : animation de boot Windows 12 (logo + spinner, HackBGRT animé)"

  local dest="$MOUNT_DIR/Windows12/boot-animation"
  local src_dir="$PROJECT_ROOT/assets/boot-animation/hackbgrt"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) copierait $src_dir -> $dest et générerait $dest/animation/frame_*.bmp (75 frames depuis video/frames/)"
    report_step "48u-boot-animation-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "${MOUNT_DIR:-}" ]]; then
    log_warn "\$MOUNT_DIR introuvable — étape SKIPPED."
    report_step "48u-boot-animation-experimental" "SKIPPED" "MOUNT_DIR absent"
    return 0
  fi

  if [[ ! -f "$src_dir/setup.exe" || ! -d "$src_dir/efi" ]]; then
    log_warn "assets/boot-animation/hackbgrt incomplet — étape SKIPPED."
    report_step "48u-boot-animation-experimental" "SKIPPED" "assets hackbgrt absents"
    return 0
  fi

  local python_bin="${HIVEX_PYTHON:-python3}"
  if ! "$python_bin" -c "import PIL" >/dev/null 2>&1; then
    log_warn "Module Python Pillow indisponible — étape SKIPPED (aucune frame générée)."
    report_step "48u-boot-animation-experimental" "SKIPPED" "Pillow indisponible"
    return 0
  fi

  rm -rf "$dest"
  mkdir -p "$dest/efi" "$dest/shim-signed" "$dest/animation"

  local f
  for f in setup.exe config.txt splash.bmp LICENSE-hackbgrt.txt; do
    if [[ -f "$src_dir/$f" ]]; then
      cp "$src_dir/$f" "$dest/$f" || true
    fi
  done
  cp "$src_dir"/efi/*.efi "$dest/efi/" 2>>"$LOG_FILE" || true
  cp "$src_dir"/shim-signed/* "$dest/shim-signed/" 2>>"$LOG_FILE" || true

  if ! "$python_bin" -I "$BUILDER_DIR/tools/gen_boot_animation_frames.py" "$dest/animation" >>"$LOG_FILE" 2>&1; then
    log_warn "Échec de la génération des frames (voir $LOG_FILE) — étape SKIPPED."
    rm -rf "$dest"
    report_step "48u-boot-animation-experimental" "SKIPPED" "génération des frames en échec"
    return 0
  fi

  local nframes
  nframes=$(find "$dest/animation" -maxdepth 1 -name 'frame_*.bmp' | wc -l | tr -d ' ')
  if [[ "$nframes" -eq 0 ]]; then
    log_warn "Aucune frame générée — étape SKIPPED."
    rm -rf "$dest"
    report_step "48u-boot-animation-experimental" "SKIPPED" "0 frame"
    return 0
  fi

  log_info "$nframes frames composées (logo + spinner) -> $dest/animation (75 attendues, 20 i/s = 3,75 s)"
  report_step "48u-boot-animation-experimental" "OK" \
    "$nframes frames + HackBGRT animé déposés dans Windows12/boot-animation — installation au 1er login (FirstLogon.ps1), rendu réel au boot UNCONFIRMED"
  return 0
}
