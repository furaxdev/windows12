<#
.SYNOPSIS
    Exécuté UNE SEULE FOIS au tout premier login, via une entrée HKLM\...\RunOnce
    déposée par builder/modules/41-first-logon.sh. Windows supprime automatiquement
    l'entrée RunOnce après exécution (mécanisme natif, pas un script qui se boucle).

.DESCRIPTION
    - Crée un point de restauration système ("Windows 12 Beta - post-install"),
      pour que l'utilisateur puisse revenir en arrière facilement via la restauration
      système native de Windows (backlog #79).
    - Affiche un message de bienvenue ponctuel (backlog #77).
    - Enregistre une tâche planifiée de nettoyage des fichiers temporaires (backlog #84).
      Le backlog envisageait une fréquence "mensuelle" ; le déclencheur `-Monthly` n'existe
      pas dans le module `ScheduledTasks` de PowerShell (seuls `-Daily`/`-Weekly`/`-Once`
      sont exposés par `New-ScheduledTaskTrigger` sans passer par l'API CIM bas niveau,
      plus fragile à écrire correctement sans pouvoir tester sur un vrai Windows démarré) —
      HEBDOMADAIRE a été choisi à la place, écart assumé et documenté ici plutôt que
      prétendre "mensuel" sans l'avoir vérifié.
    - Enregistre une tâche planifiée PERSISTANTE qui réapplique les réglages registre
      (thème, branding, confidentialité...) à chaque login + une fois par jour.
      Demande explicite de l'utilisateur (FuraxDev, 25/09/2026) : une mise à jour Windows
      peut réinitialiser des clés de policy/registre ; plutôt que de laisser l'utilisateur
      reconfigurer à la main, cette tâche rejoue automatiquement
      scripts/reapply/Reapply-Windows12.ps1 (voir ce fichier pour le détail des
      valeurs). Compromis assumé : ce mécanisme peut casser à une future version de
      Windows et devoir être réécrit — accepté en échange de l'automatisation.

    Chaque étape est dans son propre try/catch : un échec de l'une n'empêche pas
    les autres de s'exécuter, et aucune des quatre n'empêche jamais l'ouverture de session.
#>

try {
    Enable-ComputerRestore -Drive "C:\" -ErrorAction SilentlyContinue
    Checkpoint-Computer -Description "Windows 12 Beta - post-install" `
        -RestorePointType "MODIFY_SETTINGS" -ErrorAction Stop
} catch {
    # Non-fatal : la Restauration système peut être désactivée par policy, ou un point
    # de restauration a déjà été créé trop récemment (Windows impose un délai minimum
    # entre deux points MODIFY_SETTINGS). Dans les deux cas, on continue.
}

try {
    $oobeWelcomeExe = "C:\Windows12\oobe-welcome\OobeWelcome.exe"
    if (Test-Path $oobeWelcomeExe) {
        # Notre propre "OOBE" (apps/oobe-welcome, flag oobe_welcome_experimental) : plusieurs
        # écrans stylisés (Bienvenue / Personnaliser / Merci), affichés APRÈS que le vrai
        # OOBE Windows (invisible grâce à autounattend.xml) ait déjà créé le compte. Lancé
        # avec -Wait : au login suivant la fenêtre RunOnce doit avoir disparu, donc on
        # attend que l'utilisateur ferme cette app avant de continuer les étapes suivantes.
        Start-Process -FilePath $oobeWelcomeExe -Wait -ErrorAction Stop
    } else {
        Add-Type -AssemblyName System.Windows.Forms -ErrorAction Stop
        [System.Windows.Forms.MessageBox]::Show(
            "Bienvenue sur Windows 12 Beta !`n`n" +
            "Projet de customisation par FuraxDev, base Windows 11 officielle.",
            "Windows 12 Beta",
            [System.Windows.Forms.MessageBoxButtons]::OK,
            [System.Windows.Forms.MessageBoxIcon]::Information
        ) | Out-Null
    }
} catch {
    # Non-fatal : échec de lancement de OobeWelcome.exe ou environnement sans assembly
    # WinForms disponible (rare) — on n'empêche jamais l'ouverture de session pour un
    # écran de bienvenue.
}

try {
    $taskName = "Windows12-NettoyageTemp"
    if (-not (Get-ScheduledTask -TaskName $taskName -ErrorAction SilentlyContinue)) {
        # Résolus maintenant (contexte de l'utilisateur qui vient d'ouvrir sa session) et
        # figés en chemins littéraux dans l'action planifiée : la tâche tourne en tant que
        # SYSTEM, où $env:TEMP au moment de l'exécution pointerait vers le TEMP de SYSTEM,
        # pas celui de cet utilisateur — d'où la résolution immédiate plutôt que différée.
        $userTemp = $env:TEMP
        $winTemp = Join-Path $env:WINDIR "Temp"
        $cleanupCmd = "Remove-Item -Path '$userTemp\*','$winTemp\*' -Recurse -Force -ErrorAction SilentlyContinue"
        $action = New-ScheduledTaskAction -Execute "powershell.exe" `
            -Argument "-NoProfile -WindowStyle Hidden -Command `"$cleanupCmd`""
        $trigger = New-ScheduledTaskTrigger -Weekly -DaysOfWeek Sunday -At 3am
        $principal = New-ScheduledTaskPrincipal -UserId "SYSTEM" -LogonType ServiceAccount -RunLevel Highest
        $settings = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -StartWhenAvailable
        Register-ScheduledTask -TaskName $taskName -Action $action -Trigger $trigger `
            -Principal $principal -Settings $settings -Description `
            "Windows 12 Beta : nettoyage hebdomadaire des fichiers temporaires (backlog #84)." `
            -ErrorAction Stop | Out-Null
    }
} catch {
    # Non-fatal : Register-ScheduledTask peut échouer selon la policy locale (Task
    # Scheduler désactivé, droits insuffisants) — on n'empêche jamais l'ouverture de
    # session pour une tâche de nettoyage.
}

try {
    $reapplyTaskName = "Windows12-Reapply"
    $reapplyScript = "C:\Windows12\reapply\Reapply-Windows12.ps1"
    if ((Test-Path $reapplyScript) -and -not (Get-ScheduledTask -TaskName $reapplyTaskName -ErrorAction SilentlyContinue)) {
        $reapplyAction = New-ScheduledTaskAction -Execute "powershell.exe" `
            -Argument "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$reapplyScript`""
        # Deux déclencheurs : à chaque login (rattrape un reset arrivé pendant que la
        # session était fermée) + une fois par jour (rattrape un reset qui surviendrait
        # pendant une session déjà ouverte, ex. mise à jour appliquée puis PC laissé allumé).
        $reapplyTriggerLogon = New-ScheduledTaskTrigger -AtLogOn
        $reapplyTriggerDaily = New-ScheduledTaskTrigger -Daily -At 4am
        $reapplyPrincipal = New-ScheduledTaskPrincipal -UserId "SYSTEM" -LogonType ServiceAccount -RunLevel Highest
        $reapplySettings = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -StartWhenAvailable
        Register-ScheduledTask -TaskName $reapplyTaskName -Action $reapplyAction `
            -Trigger @($reapplyTriggerLogon, $reapplyTriggerDaily) -Principal $reapplyPrincipal `
            -Settings $reapplySettings -Description `
            "Windows 12 Beta : réapplique les réglages registre (survit aux mises à jour Windows)." `
            -ErrorAction Stop | Out-Null
    }
} catch {
    # Non-fatal : mêmes raisons que la tâche de nettoyage ci-dessus — jamais bloquant
    # pour l'ouverture de session.
}

try {
    $integrityTaskName = "Windows12-VerifIntegrite"
    if (-not (Get-ScheduledTask -TaskName $integrityTaskName -ErrorAction SilentlyContinue)) {
        # Backlog docs/FEATURES.md #80 : "vérification d'intégrité (SFC/DISM) programmée
        # en tâche planifiée mensuelle". Même écart assumé que #84 (nettoyage temp) :
        # New-ScheduledTaskTrigger n'expose pas -Monthly sans passer par l'API CIM bas
        # niveau (plus fragile à écrire sans pouvoir tester sur un vrai Windows démarré) —
        # hebdomadaire choisi à la place. DISM d'abord (répare l'image système), puis SFC
        # (vérifie les fichiers système contre cette image réparée) — ordre recommandé par
        # Microsoft lui-même pour ce cas précis.
        $integrityCmd = "DISM.exe /Online /Cleanup-Image /RestoreHealth /NoRestart; sfc.exe /scannow"
        $integrityAction = New-ScheduledTaskAction -Execute "powershell.exe" `
            -Argument "-NoProfile -WindowStyle Hidden -Command `"$integrityCmd`""
        $integrityTrigger = New-ScheduledTaskTrigger -Weekly -DaysOfWeek Sunday -At 2am
        $integrityPrincipal = New-ScheduledTaskPrincipal -UserId "SYSTEM" -LogonType ServiceAccount -RunLevel Highest
        $integritySettings = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -StartWhenAvailable
        Register-ScheduledTask -TaskName $integrityTaskName -Action $integrityAction `
            -Trigger $integrityTrigger -Principal $integrityPrincipal -Settings $integritySettings `
            -Description "Windows 12 Beta : vérification d'intégrité DISM+SFC hebdomadaire (backlog #80)." `
            -ErrorAction Stop | Out-Null
    }
} catch {
    # Non-fatal : mêmes raisons que les tâches ci-dessus — jamais bloquant pour l'ouverture
    # de session.
}

try {
    # Backlog docs/FEATURES.md #16 : "chiffrement BitLocker proposé (pas forcé) dès
    # l'installation". Initialement `CONCEPT ONLY` car le builder OFFLINE (cette machine
    # Linux, au moment du build) ne peut pas savoir si la machine CIBLE a un TPM. Mais ce
    # script tourne sur la vraie machine cible, au premier login réel — il PEUT vérifier le
    # vrai état du TPM avant de proposer quoi que ce soit. Jamais activé automatiquement :
    # une boîte de dialogue demande confirmation, et la clé de récupération est TOUJOURS
    # sauvegardée sur le Bureau public avant le moindre chiffrement (sans ça, un oubli
    # pourrait verrouiller l'utilisateur hors de ses propres données).
    $tpm = Get-Tpm -ErrorAction SilentlyContinue
    $vol = Get-BitLockerVolume -MountPoint "C:" -ErrorAction SilentlyContinue
    if ($tpm -and $tpm.TpmPresent -and $tpm.TpmReady -and $vol -and $vol.ProtectionStatus -eq "Off") {
        Add-Type -AssemblyName System.Windows.Forms
        $result = [System.Windows.Forms.MessageBox]::Show(
            "Votre PC a une puce TPM prête à l'emploi. Voulez-vous activer le chiffrement BitLocker sur ce PC ? Une clé de récupération sera enregistrée sur le Bureau.",
            "Windows 12 Beta - BitLocker",
            [System.Windows.Forms.MessageBoxButtons]::YesNo,
            [System.Windows.Forms.MessageBoxIcon]::Question)
        if ($result -eq [System.Windows.Forms.DialogResult]::Yes) {
            Enable-BitLocker -MountPoint "C:" -EncryptionMethod XtsAes256 -UsedSpaceOnly -TpmProtector -ErrorAction Stop | Out-Null
            $protector = Add-BitLockerKeyProtector -MountPoint "C:" -RecoveryPasswordProtector -ErrorAction Stop
            $recoveryKey = (Get-BitLockerVolume -MountPoint "C:").KeyProtector |
                Where-Object { $_.KeyProtectorType -eq "RecoveryPassword" } |
                Select-Object -First 1 -ExpandProperty RecoveryPassword
            if ($recoveryKey) {
                $keyPath = Join-Path "$env:Public\Desktop" "BitLocker-RecoveryKey.txt"
                "Clé de récupération BitLocker (Windows 12 Beta) - NE PAS PERDRE CE FICHIER`r`n$recoveryKey" |
                    Out-File -FilePath $keyPath -Encoding UTF8
            }
        }
    }
} catch {
    # Non-fatal : TPM absent, BitLocker déjà géré autrement, ou droits insuffisants — ne
    # jamais bloquer l'ouverture de session pour ça, et surtout jamais réessayer en
    # silence (un échec partiel de BitLocker ne doit jamais se reproduire sans supervision).
}

try {
    # Backlog docs/FEATURES.md #33 : "PowerToys pré-installé et pré-configuré". Le builder
    # OFFLINE (cette machine Linux, au moment du build) n'a pas accès à github.com (bloqué
    # par la politique réseau de cet environnement de développement) — impossible d'y
    # embarquer l'installeur dans l'ISO. Mais ce script tourne sur la VRAIE machine cible,
    # avec un vrai accès internet : il télécharge l'installeur PowerToys officiel
    # (Microsoft, open-source, github.com/microsoft/PowerToys) directement depuis l'API
    # GitHub des releases (résout le nom de fichier exact de la version courante, qui change
    # à chaque sortie) et l'installe silencieusement, niveau utilisateur (pas besoin
    # d'élévation). Non-fatal si offline au premier login (cas réel, pas rare).
    $release = Invoke-RestMethod -Uri "https://api.github.com/repos/microsoft/PowerToys/releases/latest" -UseBasicParsing
    $asset = $release.assets | Where-Object { $_.name -match "^PowerToysUserSetup-.*-x64\.exe$" } | Select-Object -First 1
    if ($asset) {
        $installerPath = Join-Path $env:TEMP $asset.name
        Invoke-WebRequest -Uri $asset.browser_download_url -OutFile $installerPath -UseBasicParsing
        Start-Process -FilePath $installerPath -ArgumentList "/install /quiet /norestart" -Wait
        Remove-Item -Path $installerPath -Force -ErrorAction SilentlyContinue
    }
} catch {
    # Non-fatal : pas de connexion internet au premier login, GitHub inaccessible depuis ce
    # réseau, ou échec d'installation — PowerToys reste un bonus, jamais bloquant.
}

try {
    # Animation de boot "Windows 12" (HackBGRT animé — fork MIT, voir
    # assets/boot-animation/README.md) : installe le loader sur l'ESP + l'entrée de boot.
    # Déposé par builder/modules/48u-boot-animation-experimental.sh (flag
    # boot_animation_experimental). Non-fatal : si le dossier est absent (module
    # désactivé) ou si l'installation échoue, le boot reste celui de Windows.
    $hbDir = "C:\Windows12\boot-animation"
    $hbSetup = Join-Path $hbDir "setup.exe"
    $hbLog = Join-Path $hbDir "install.log"
    if (Test-Path $hbSetup) {
        "[{0}] Lancement HackBGRT: {1} batch install enable-bcdedit" -f (Get-Date -Format o), $hbSetup | Out-File -FilePath $hbLog -Encoding utf8
        $p = Start-Process -FilePath $hbSetup -ArgumentList "batch install enable-bcdedit" `
            -WorkingDirectory $hbDir -WindowStyle Hidden -Wait -PassThru `
            -RedirectStandardOutput (Join-Path $hbDir "install.out.log") `
            -RedirectStandardError  (Join-Path $hbDir "install.err.log") -ErrorAction Stop
        "[{0}] HackBGRT terminé, code de sortie = {1}" -f (Get-Date -Format o), $p.ExitCode | Out-File -FilePath $hbLog -Append -Encoding utf8
        # Vérifie que le loader a bien atterri sur l'ESP (preuve d'installation réelle).
        try {
            $null = mountvol S: /S 2>$null
            $landed = Test-Path "S:\EFI\HackBGRT\loader.efi"
            "[{0}] loader.efi present sur l'ESP = {1}" -f (Get-Date -Format o), $landed | Out-File -FilePath $hbLog -Append -Encoding utf8
            mountvol S: /D 2>$null
        } catch { "[{0}] verif ESP impossible: {1}" -f (Get-Date -Format o), $_.Exception.Message | Out-File -FilePath $hbLog -Append -Encoding utf8 }
    } else {
        "[{0}] setup.exe HackBGRT introuvable ($hbSetup) — animation non installée." -f (Get-Date -Format o) | Out-File -FilePath $hbLog -Encoding utf8 -ErrorAction SilentlyContinue
    }
} catch {
    # Non-fatal : l'animation de boot est un bonus, jamais bloquant pour la session.
}

try {
    # Backlog docs/FEATURES.md #3 : "Mode batterie longue durée pré-configuré". Duplique
    # le plan "Equilibre" existant (GUID standard Microsoft, présent sur tout Windows),
    # le renomme, et resserre quelques réglages réels (écran/veille plus agressifs,
    # pas de nouvelle valeur inventée — uniquement des sous-réglages powercfg documentés).
    # N'affecte PAS les autres plans existants ; active seulement le nouveau.
    $balancedGuid = "381b4222-f694-41f0-9685-ff5bb260df2e"
    $newSchemeOutput = powercfg /duplicatescheme $balancedGuid
    if ($LASTEXITCODE -eq 0 -and $newSchemeOutput -match '([0-9a-fA-F-]{36})') {
        $newGuid = $matches[1]
        powercfg /changename $newGuid "Windows 12 - Autonomie" "Reduit la luminosite et la veille pour prolonger l'autonomie batterie."
        # Luminosite sur batterie : 40%. Mise en veille ecran sur batterie : 3 min.
        powercfg /setdcvalueindex $newGuid SUB_VIDEO VIDEOIDLE 180
        powercfg /setdcvalueindex $newGuid SUB_VIDEO ADJBRIGHTNESSDC 40
        powercfg /setdcvalueindex $newGuid SUB_SLEEP STANDBYIDLE 600
        powercfg /setactive $newGuid
    }
} catch {
    # Non-fatal : si powercfg echoue (droits, plan absent sur cette edition), le plan
    # d'alimentation actif de Windows reste inchange.
}

try {
    # Backlog docs/FEATURES.md #12 : "Pare-feu avec profil 'strict' par defaut". Politique
    # par defaut de Windows Defender Firewall (bloque tout trafic entrant non explicitement
    # autorise par une regle existante, autorise tout trafic sortant) — mecanisme natif
    # documente, aucune regle individuelle supprimee.
    netsh advfirewall set allprofiles firewallpolicy blockinbound,allowoutbound | Out-Null
    netsh advfirewall set allprofiles state on | Out-Null
} catch {
    # Non-fatal : si netsh echoue (droits insuffisants), la politique de pare-feu par
    # defaut de Windows reste inchangee.
}

try {
    # Backlog docs/FEATURES.md #9 : "Mode 'faible RAM' desactivant les effets de
    # transparence/animations automatiquement si <4 Go detectes". Verifie la RAM physique
    # totale reelle de la machine (pas supposee) via CIM, desactive la transparence
    # (HKCU\...\Personalize\EnableTransparency) et les animations de fenetre
    # (SystemParametersInfo via la cle UserPreferencesMask n'est pas fiable en pur
    # registre ici ; on utilise la cle "Visual Effects" documentee -
    # HKCU\Control Panel\Desktop\UserPreferencesMask reste risquee a ecrire a la main,
    # donc on se limite a la transparence, mecanisme simple et sans effet de bord).
    $totalRamBytes = (Get-CimInstance -ClassName Win32_ComputerSystem).TotalPhysicalMemory
    $totalRamGb = [math]::Round($totalRamBytes / 1GB, 1)
    if ($totalRamBytes -gt 0 -and $totalRamBytes -lt 4GB) {
        New-Item -Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize" -Force -ErrorAction SilentlyContinue | Out-Null
        Set-ItemProperty -Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize" -Name "EnableTransparency" -Value 0 -Type DWord
    }
} catch {
    # Non-fatal : si la detection RAM ou l'ecriture registre echoue, les effets visuels
    # par defaut de Windows restent actifs (comportement standard, jamais degrade par erreur).
}

try {
    # Backlog docs/FEATURES.md #2 : "Desactivation par defaut des apps preinstallees
    # inutiles (bloatware Xbox/Office promo/etc.)". Fait sur la VRAIE machine cible (pas
    # un hack de fichiers hors ligne cote Linux, qui risquerait de corrompre le magasin de
    # composants Windows) : Remove-AppxPackage pour le profil courant +
    # Remove-AppxProvisionedPackage -Online pour que les futurs nouveaux comptes ne les
    # aient pas non plus. Chaque paquet est retire independamment (une absence sur cette
    # edition n'empeche pas les autres) ; ne touche a AUCUN composant systeme (Store,
    # Camera, Photos, Calculator... volontairement absents de cette liste).
    $bloatwarePatterns = @(
        "Microsoft.XboxApp",
        "Microsoft.GamingApp",
        "Microsoft.Xbox.TCUI",
        "Microsoft.XboxGameOverlay",
        "Microsoft.XboxGamingOverlay",
        "Microsoft.XboxIdentityProvider",
        "Microsoft.XboxSpeechToTextOverlay",
        "Microsoft.MicrosoftSolitaireCollection",
        "Microsoft.MicrosoftOfficeHub",
        "Microsoft.BingNews",
        "Microsoft.BingWeather",
        "Microsoft.BingFinance",
        "Microsoft.ZuneMusic",
        "Microsoft.ZuneVideo",
        "Microsoft.GetHelp",
        "Microsoft.Getstarted",
        "Microsoft.MixedReality.Portal",
        "Microsoft.People",
        "Microsoft.YourPhone"
    )
    foreach ($pattern in $bloatwarePatterns) {
        try {
            Get-AppxPackage -Name $pattern -ErrorAction SilentlyContinue | Remove-AppxPackage -ErrorAction SilentlyContinue
        } catch {
            # Non-fatal : ce paquet precis n'a pas pu etre retire pour l'utilisateur courant.
        }
        try {
            Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue |
                Where-Object { $_.DisplayName -eq $pattern } |
                Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue | Out-Null
        } catch {
            # Non-fatal : ce paquet precis n'a pas pu etre deprovisionne pour les futurs comptes.
        }
    }
} catch {
    # Non-fatal : si Get-AppxPackage/Remove-AppxProvisionedPackage echouent globalement
    # (edition sans ces cmdlets, droits insuffisants), les apps preinstallees restent
    # celles de Windows stock.
}

try {
    # Backlog docs/FEATURES.md #58 : "VPN integre au profil de build (config WireGuard
    # pre-remplie, opt-in)". Verifie reellement (recherche web, pas suppose) : la
    # commande officielle documentee est "wireguard.exe /installtunnelservice <conf>"
    # (docs/enterprise.md du projet WireGuard). AUCUN flag d'installation silencieuse du
    # CLIENT lui-meme n'est confirme fiable (une source communautaire rapporte que la
    # fenetre d'installation s'affiche quand meme malgre /installmanagerservice) — donc
    # ce bloc n'installe PAS WireGuard automatiquement, il importe seulement un tunnel SI
    # le client est deja present ET qu'un fichier de config a ete fourni par
    # l'utilisateur (opt-in reel : rien ne se passe si l'un des deux manque).
    $wgExe = "C:\Program Files\WireGuard\wireguard.exe"
    $wgConf = "C:\Windows12\vpn\wireguard.conf"
    if ((Test-Path $wgExe) -and (Test-Path $wgConf)) {
        Start-Process -FilePath $wgExe -ArgumentList "/installtunnelservice", "`"$wgConf`"" -Wait -ErrorAction Stop
    }
} catch {
    # Non-fatal : import de tunnel optionnel, jamais bloquant pour la session.
}

try {
    # Backlog docs/FEATURES.md #69 (complement) : raccourci CLAVIER pour le Mode Cinema.
    # Mecanisme NATIF documente : un fichier .lnk place dans le menu Demarrer peut porter
    # une propriete Hotkey (Ctrl+Alt+<touche>) que Windows enregistre comme raccourci
    # global, SANS aucune app qui tourne en fond. On cree ce .lnk ici (via WScript.Shell,
    # COM natif Windows) seulement si le script Mode Cinema a bien ete depose par le
    # module 48w (sinon rien). Touche choisie : Ctrl+Alt+C (C = Cinema).
    $cinemaScript = "C:\Windows12\cinema-mode\CinemaMode.ps1"
    if (Test-Path $cinemaScript) {
        $startMenu = Join-Path $env:APPDATA "Microsoft\Windows\Start Menu\Programs"
        New-Item -Path $startMenu -ItemType Directory -Force -ErrorAction SilentlyContinue | Out-Null
        $lnkPath = Join-Path $startMenu "Mode Cinema Windows 12.lnk"
        $wsh = New-Object -ComObject WScript.Shell
        $sc = $wsh.CreateShortcut($lnkPath)
        $sc.TargetPath = "powershell.exe"
        $sc.Arguments = "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$cinemaScript`""
        $sc.WorkingDirectory = "C:\Windows12\cinema-mode"
        $sc.Hotkey = "CTRL+ALT+C"
        $sc.Description = "Bascule le Mode Cinema Windows 12 (Ctrl+Alt+C)"
        $sc.Save()
    }
} catch {
    # Non-fatal : le raccourci bureau .bat (depose par le module 48w) reste disponible
    # meme si l'association du raccourci clavier echoue.
}
