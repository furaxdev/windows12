#!/usr/bin/env bash
# 48z-setup-native-experimental.sh — remplace le frontend du Windows Setup par NOTRE setup
# natif "Windows 12" (apps/setup-native/, Win32+GDI+), via winpeshl.ini dans boot.wim.
#
# ⚠️ EXPERIMENTAL, TRÈS SENSIBLE, désactivé par défaut. À tester en VM JETABLE uniquement :
# notre setup PILOTE une vraie install (diskpart /clean du disque 0 + DISM + bcdboot via
# X:\Setup\install.cmd). diskpart efface le disque 0 — jamais sur une machine de prod.
#
# Mécanisme (100% documenté, aucun binaire signé patché) :
# - winpeshl.ini (Windows\System32) décide ce que WinPE lance au boot au lieu de setup.exe.
#   On y met : wpeinit.exe puis X:\Setup\Win12Setup.exe (notre frontend natif).
# - Win12Setup.exe (lancé depuis \Setup\) affiche l'UI façon vidéo ; au clic "Next" il lance
#   X:\Setup\install.cmd qui orchestre les OUTILS Microsoft (diskpart/DISM/bcdboot).
# - Le vrai setup.exe n'est jamais modifié ni supprimé ; il n'est simplement plus lancé.
#
# ⚠️ Rendu/fonctionnement réel : UNCONFIRMED tant que non testé en VM.

module_48z_setup_native_experimental() {
  log_step "48z-setup-native-experimental : remplace le frontend Setup par notre setup natif Windows 12 (EXPERIMENTAL)"

  local app_src="$PROJECT_ROOT/apps/setup-native"
  local boot_wim="$EXTRACT_DIR/sources/boot.wim"
  local setup_index=2
  local boot_mount="$WORK_DIR/mount-boot-native"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) compilerait apps/setup-native (mingw) et injecterait Win12Setup.exe + install.cmd + winpeshl.ini dans boot.wim"
    report_step "48z-setup-native-experimental" "DRY-RUN"
    return 0
  fi
  if [[ ! -d "$app_src" ]]; then
    log_warn "apps/setup-native absent — étape SKIPPED."; report_step "48z-setup-native-experimental" "SKIPPED" "source absente"; return 0
  fi
  if [[ ! -f "$boot_wim" ]]; then
    log_warn "boot.wim absent — étape SKIPPED."; report_step "48z-setup-native-experimental" "SKIPPED" "boot.wim absent"; return 0
  fi

  # 1) Compilateur croisé mingw (installe si absent)
  local CXX="x86_64-w64-mingw32-g++" WRES="x86_64-w64-mingw32-windres"
  if ! command -v "$CXX" >/dev/null 2>&1; then
    log_info "mingw-w64 absent, installation (apt)..."
    apt-get install -y gcc-mingw-w64-x86-64 g++-mingw-w64-x86-64 >>"$LOG_FILE" 2>&1 || true
  fi
  if ! command -v "$CXX" >/dev/null 2>&1; then
    log_warn "mingw-w64 indisponible — impossible de compiler setup-native. Étape SKIPPED."
    report_step "48z-setup-native-experimental" "SKIPPED" "mingw indisponible"; return 0
  fi

  # 2) Compilation de Win12Setup.exe (statique, deps WinPE uniquement)
  local build="$WORK_DIR/setup-native-build"; mkdir -p "$build"
  cp "$app_src/win12setup.cpp" "$app_src/app.rc" "$app_src/illus_activate.png" "$build/" || {
    log_warn "fichiers source incomplets — SKIPPED."; report_step "48z-setup-native-experimental" "SKIPPED" "sources incompletes"; return 0; }
  ( cd "$build" && "$WRES" app.rc -O coff -o app_res.o ) >>"$LOG_FILE" 2>&1
  if ! ( cd "$build" && "$CXX" -O2 -municode win12setup.cpp app_res.o -o Win12Setup.exe \
        -mwindows -static -static-libgcc -static-libstdc++ -lgdiplus -lgdi32 -luser32 -lole32 ) >>"$LOG_FILE" 2>&1; then
    log_warn "Échec compilation Win12Setup.exe (voir log) — SKIPPED."
    report_step "48z-setup-native-experimental" "SKIPPED" "compilation en échec"; return 0
  fi
  [[ -f "$build/Win12Setup.exe" ]] || { log_warn "Win12Setup.exe non produit — SKIPPED."; report_step "48z-setup-native-experimental" "SKIPPED" "exe absent"; return 0; }
  log_info "Win12Setup.exe compilé ($(du -h "$build/Win12Setup.exe" | cut -f1))."

  # 3) Montage de boot.wim (index 2, setup WinPE) en lecture/écriture
  mkdir -p "$boot_mount"
  if ! wimlib-imagex mountrw "$boot_wim" "$setup_index" "$boot_mount" >>"$LOG_FILE" 2>&1; then
    log_warn "Montage boot.wim échoué — SKIPPED."; report_step "48z-setup-native-experimental" "SKIPPED" "mount boot.wim échoué"; return 0
  fi

  # 4) Dépôt des fichiers
  local ok=1
  mkdir -p "$boot_mount/Setup" || ok=0
  cp "$build/Win12Setup.exe"       "$boot_mount/Setup/"       || ok=0
  cp "$app_src/winpe/install.cmd"  "$boot_mount/Setup/"       || ok=0
  cp "$app_src/winpe/diskpart.txt" "$boot_mount/Setup/"       || ok=0
  cp "$app_src/winpe/winpeshl.ini" "$boot_mount/Windows/System32/winpeshl.ini" || ok=0

  # 5) Démontage avec commit
  if ! wimlib-imagex unmount "$boot_mount" --commit >>"$LOG_FILE" 2>&1; then
    log_warn "Démontage/commit boot.wim échoué."; wimlib-imagex unmount "$boot_mount" >>"$LOG_FILE" 2>&1 || true
    report_step "48z-setup-native-experimental" "SKIPPED" "commit boot.wim échoué"; return 0
  fi

  if [[ "$ok" -eq 1 ]]; then
    report_step "48z-setup-native-experimental" "OK" \
      "Win12Setup.exe + install.cmd + winpeshl.ini injectés dans boot.wim (remplace le frontend Setup). Rendu/install réels UNCONFIRMED — test VM jetable requis."
  else
    report_step "48z-setup-native-experimental" "PARTIAL" "dépôt incomplet (voir log)"
  fi
  return 0
}
