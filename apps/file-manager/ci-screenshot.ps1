# ci-screenshot.ps1 — rend le File explorer Windows 12 maison sur un runner Windows et en
# capture une image, pour vérifier le rendu réel (acrylic DWM + vraies icônes shell chargées
# au runtime) sans allumer de machine.
#
# Pour permettre un calque pixel-à-pixel avec la vidéo concept (frame 06:44, cadre 1920x1080) :
#   1) passe l'écran du runner en 1920x1080 (il démarre en 1024x768) ;
#   2) pose le wallpaper du projet pour que l'acrylic se fonde comme dans la vidéo ;
#   3) lance l'app (elle se positionne elle-même à l'origine de la vidéo) et capture l'écran principal.
# Tout est non bloquant : un échec émet un ::warning:: mais ne casse pas la CI.

$ErrorActionPreference = "Stop"
try {
    Add-Type -AssemblyName System.Windows.Forms
    Add-Type -AssemblyName System.Drawing

    # --- 1) Résolution 1920x1080 via ChangeDisplaySettings -------------------------------
    $dispSrc = @"
using System;
using System.Runtime.InteropServices;
public class Disp {
  [DllImport("user32.dll")] public static extern int ChangeDisplaySettings(ref DEVMODE d, int f);
  [DllImport("user32.dll")] public static extern bool EnumDisplaySettings(string dev, int mode, ref DEVMODE d);
  [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Ansi)] public struct DEVMODE {
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst=32)] public string dmDeviceName;
    public short dmSpecVersion, dmDriverVersion, dmSize, dmDriverExtra;
    public int dmFields; public int dmPositionX, dmPositionY; public int dmDisplayOrientation, dmDisplayFixedOutput;
    public short dmColor, dmDuplex, dmYResolution, dmTTOption, dmCollate;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst=32)] public string dmFormName;
    public short dmLogPixels; public int dmBitsPerPel, dmPelsWidth, dmPelsHeight;
    public int dmDisplayFlags, dmDisplayFrequency, dmICMMethod, dmICMIntent, dmMediaType, dmDitherType, dmReserved1, dmReserved2, dmPanningWidth, dmPanningHeight;
  }
}
"@
    Add-Type $dispSrc
    $dm = New-Object Disp+DEVMODE
    $dm.dmDeviceName = ""; $dm.dmFormName = ""
    $dm.dmSize = [short][System.Runtime.InteropServices.Marshal]::SizeOf($dm)
    [void][Disp]::EnumDisplaySettings($null, -1, [ref]$dm)
    $dm.dmPelsWidth = 1920; $dm.dmPelsHeight = 1080
    $dm.dmFields = 0x80000 -bor 0x100000   # DM_PELSWIDTH | DM_PELSHEIGHT
    $r = [Disp]::ChangeDisplaySettings([ref]$dm, 0)
    Start-Sleep -Seconds 2
    Write-Host "ChangeDisplaySettings(1920x1080) => $r (0 = OK)"

    # --- 2) Wallpaper du projet (fond pour l'acrylic) ------------------------------------
    $wp = Join-Path (Get-Location) "assets/wallpapers/furax-wave-primary.jpg"
    if (Test-Path $wp) {
        $wpSrc = @"
using System.Runtime.InteropServices;
public class WP { [DllImport("user32.dll", CharSet=CharSet.Auto)] public static extern int SystemParametersInfo(int a, int u, string p, int w); }
"@
        Add-Type $wpSrc
        [void][WP]::SystemParametersInfo(20, 0, $wp, 3)   # SPI_SETDESKWALLPAPER, update + notify
        Start-Sleep -Seconds 1
        Write-Host "Wallpaper posé : $wp"
    } else {
        Write-Host "Wallpaper introuvable ($wp) — capture sur fond par défaut."
    }

    # --- 3) Lance l'app et capture l'écran principal -------------------------------------
    $exe = Get-ChildItem -Path apps/file-manager -Recurse -Filter Windows12Files.exe |
        Where-Object { $_.FullName -match '\\publish\\' } | Select-Object -First 1
    if (-not $exe) { throw "Windows12Files.exe introuvable" }
    $proc = Start-Process -FilePath $exe.FullName -PassThru
    Start-Sleep -Seconds 8

    $b = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
    $bmp = New-Object System.Drawing.Bitmap $b.Width, $b.Height
    $gfx = [System.Drawing.Graphics]::FromImage($bmp)
    $gfx.CopyFromScreen($b.Location, [System.Drawing.Point]::Empty, $b.Size)
    New-Item -ItemType Directory -Force -Path screenshots | Out-Null
    $bmp.Save((Join-Path (Get-Location) "screenshots/file-explorer.png"))
    $gfx.Dispose(); $bmp.Dispose()
    Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue
    Write-Host "OK : capture $($b.Width)x$($b.Height) enregistrée dans screenshots/file-explorer.png"
}
catch {
    Write-Host "::warning::Capture d'écran impossible sur ce runner : $($_.Exception.Message)"
}
