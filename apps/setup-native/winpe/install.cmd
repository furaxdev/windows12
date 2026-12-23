@echo off
rem =====================================================================
rem Windows 12 Setup - backend d'installation (lancé par Win12Setup.exe)
rem Pilote les OUTILS Microsoft (diskpart/DISM/bcdboot) : aucun moteur maison.
rem =====================================================================
setlocal
set LOG=X:\Setup\install.log
echo [%date% %time%] demarrage install >> "%LOG%"

rem 1) Trouve le media d'install (lecteur contenant sources\install.wim)
set SRC=
for %%D in (C D E F G H I J K L M N O P Q R) do (
  if exist %%D:\sources\install.wim set SRC=%%D:
)
if "%SRC%"=="" ( echo install.wim introuvable >> "%LOG%" & echo ERREUR: install.wim introuvable & pause & exit /b 1 )
echo media source = %SRC% >> "%LOG%"

rem 2) Partitionne (GPT UEFI)
diskpart /s X:\Setup\diskpart.txt >> "%LOG%" 2>&1
if errorlevel 1 ( echo diskpart a echoue >> "%LOG%" & exit /b 1 )

rem 3) Applique l'image Windows (index 1 = Core/Home)
dism /Apply-Image /ImageFile:%SRC%\sources\install.wim /Index:1 /ApplyDir:W:\ >> "%LOG%" 2>&1
if errorlevel 1 ( echo DISM a echoue >> "%LOG%" & exit /b 1 )

rem 4) Applique notre autounattend (skip OOBE + compte local + FirstLogon/oobe-welcome/HackBGRT)
if exist %SRC%\autounattend.xml (
  if not exist W:\Windows\Panther mkdir W:\Windows\Panther
  copy /y %SRC%\autounattend.xml W:\Windows\Panther\unattend.xml >> "%LOG%" 2>&1
)

rem 5) Rend le disque bootable (UEFI)
W:\Windows\System32\bcdboot W:\Windows /s S: /f UEFI >> "%LOG%" 2>&1
if errorlevel 1 ( echo bcdboot a echoue >> "%LOG%" & exit /b 1 )

echo [%date% %time%] install OK, redemarrage >> "%LOG%"
wpeutil reboot
