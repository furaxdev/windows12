#!/usr/bin/env bash
# 48s-local-share-experimental.sh — compile ET dépose "Windows 12 - Partage local"
# (apps/local-share/), partage de fichiers façon AirDrop entre PC du même réseau.
#
# Backlog docs/FEATURES.md #57 : "Partage de fichiers local simplifié (façon AirDrop)
# entre PC" — initialement `CONCEPT ONLY` ("nécessiterait une vraie app propriétaire,
# hors périmètre"), recadré : une vraie app EST faisable, mais ne devait pas être bâclée
# — un service qui écrit des fichiers reçus du réseau sans authentification est un vrai
# vecteur d'attaque.
#
# ⚠️ Conception sécurité (voir apps/local-share/Program.cs pour le détail) : AUCUN
# octet de fichier n'est jamais écrit sur le disque sans un clic explicite "Accepter" —
# le protocole lit d'abord un en-tête (nom expéditeur/fichier/taille), affiche une boîte
# de dialogue de confirmation, et ne lit la suite du flux réseau (les données réelles)
# qu'après acceptation. La découverte des pairs (diffusion UDP) n'annonce qu'un nom de
# machine, jamais d'écriture de fichier à ce stade.
#
# ⚠️ Honnêteté : COMPILATION vérifiée réellement (dotnet publish, PE32+ confirmé). Le
# protocole réseau (découverte UDP + transfert TCP + boîte de dialogue de consentement)
# est codé et compile, mais son fonctionnement réel entre deux vraies machines Windows
# reste `UNCONFIRMED` — pas de réseau Windows multi-machines testable dans cet
# environnement de dev.

module_48s_local_share_experimental() {
  log_step "48s-local-share-experimental : compilation + dépôt du partage de fichiers local (EXPERIMENTAL)"

  local app_src_dir="$PROJECT_ROOT/apps/local-share"
  local dest_dir="$MOUNT_DIR/Windows12/local-share"

  if [[ "${DRY_RUN:-0}" -eq 1 ]]; then
    log_info "(dry-run) compilerait $app_src_dir (dotnet publish -r win-x64) -> $dest_dir"
    report_step "48s-local-share-experimental" "DRY-RUN"
    return 0
  fi

  if [[ ! -d "$app_src_dir" ]]; then
    log_warn "Dossier source introuvable : $app_src_dir — étape SKIPPED."
    report_step "48s-local-share-experimental" "SKIPPED" "source absente"
    return 0
  fi

  local dotnet_bin=""
  local candidates=()
  [[ -n "${DOTNET_ROOT:-}" ]] && candidates+=("$DOTNET_ROOT/dotnet")
  candidates+=("/opt/dotnet/dotnet")
  [[ -n "$(command -v dotnet 2>/dev/null)" ]] && candidates+=("$(command -v dotnet)")
  for candidate in "${candidates[@]}"; do
    if [[ -x "$candidate" ]]; then
      dotnet_bin="$candidate"
      break
    fi
  done
  if [[ -z "$dotnet_bin" ]]; then
    log_warn ".NET SDK introuvable — impossible de compiler apps/local-share. Étape SKIPPED."
    report_step "48s-local-share-experimental" "SKIPPED" ".NET SDK indisponible"
    return 0
  fi
  log_info ".NET SDK trouvé : $dotnet_bin ($("$dotnet_bin" --version 2>/dev/null))"

  log_info "Compilation du partage de fichiers local (dotnet publish -r win-x64 --self-contained)..."
  local publish_dir="$app_src_dir/bin/Release/net8.0-windows/win-x64/publish"
  if ! DOTNET_CLI_TELEMETRY_OPTOUT=1 "$dotnet_bin" publish "$app_src_dir/LocalShare.csproj" \
      -c Release -r win-x64 --self-contained true >>"$LOG_FILE" 2>&1; then
    log_warn "Échec de la compilation de apps/local-share (voir $LOG_FILE) — étape SKIPPED, rien déposé."
    report_step "48s-local-share-experimental" "SKIPPED" "échec compilation dotnet"
    return 0
  fi
  if [[ ! -f "$publish_dir/Windows12LocalShare.exe" ]]; then
    log_warn "Compilation dotnet réussie mais Windows12LocalShare.exe introuvable dans $publish_dir — étape SKIPPED."
    report_step "48s-local-share-experimental" "SKIPPED" "exe absent après compilation"
    return 0
  fi

  mkdir -p "$dest_dir"
  cp "$publish_dir/Windows12LocalShare.exe" "$dest_dir/Windows12LocalShare.exe"
  log_info "Exécutable déposé : C:\\Windows12\\local-share\\Windows12LocalShare.exe"

  local desktop_dir="$MOUNT_DIR/Users/Public/Desktop"
  if [[ -d "$desktop_dir" ]]; then
    cat > "$desktop_dir/Partage local Windows 12.bat" <<'EOF'
@echo off
start "" "C:\Windows12\local-share\Windows12LocalShare.exe"
EOF
    log_info "Raccourci bureau déposé : 'Partage local Windows 12.bat'"
    report_step "48s-local-share-experimental" "OK" "exe compilé+déposé + raccourci bureau (protocole réseau réel UNCONFIRMED)"
  else
    log_warn "Dossier Bureau public introuvable ($desktop_dir) — exe déposé mais pas de raccourci."
    report_step "48s-local-share-experimental" "PARTIAL" "exe déposé, raccourci bureau SKIPPED (dossier absent)"
  fi
  return 0
}
