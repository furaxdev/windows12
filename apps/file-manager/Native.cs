using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

namespace Windows12Files;

// P/Invoke vers des API Win32 STANDARD et publiquement documentées.
// - DwmSetWindowAttribute : matériau acrylic + coins arrondis natifs Windows 11.
// - SHGetFileInfo / SHGetImageList : récupèrent les VRAIES icônes du shell Windows 11
//   DEPUIS la machine de l'utilisateur, au runtime. Aucune icône Microsoft n'est
//   téléchargée ni embarquée dans ce dépôt : l'app demande au système les icônes déjà
//   présentes sous la licence Windows de l'utilisateur, exactement comme le vrai
//   Explorateur. Rien n'est redistribué.
internal static class Native
{
    // ---------- Acrylic / coins arrondis ----------
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int val, int size);

    private const int DWMWA_SYSTEMBACKDROP_TYPE = 38;
    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    private const int DWMSBT_TRANSIENTWINDOW = 3; // Acrylic
    private const int DWMWCP_ROUND = 2;

    internal static void ApplyAcrylic(IntPtr hwnd)
    {
        try
        {
            int backdrop = DWMSBT_TRANSIENTWINDOW;
            DwmSetWindowAttribute(hwnd, DWMWA_SYSTEMBACKDROP_TYPE, ref backdrop, sizeof(int));
            int corner = DWMWCP_ROUND;
            DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref corner, sizeof(int));
        }
        catch { /* DWM indisponible : fenêtre opaque, non fatal */ }
    }

    // ---------- Icônes réelles du shell ----------
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct SHFILEINFO
    {
        public IntPtr hIcon;
        public int iIcon;
        public uint dwAttributes;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string szDisplayName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)] public string szTypeName;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr SHGetFileInfo(string pszPath, uint dwFileAttributes, ref SHFILEINFO psfi, uint cbFileInfo, uint uFlags);

    [DllImport("shell32.dll")]
    private static extern int SHGetImageList(int iImageList, ref Guid riid, out IImageList ppv);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(IntPtr hIcon);

    [ComImport, Guid("46EB5926-582E-4017-9FDF-E8998DAA0950"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IImageList
    {
        int Add(IntPtr hbmImage, IntPtr hbmMask, ref int pi);
        int ReplaceIcon(int i, IntPtr hicon, ref int pi);
        int SetOverlayImage(int iImage, int iOverlay);
        int Replace(int i, IntPtr hbmImage, IntPtr hbmMask);
        int AddMasked(IntPtr hbmImage, int crMask, ref int pi);
        int Draw(IntPtr pimldp);
        int Remove(int i);
        int GetIcon(int i, int flags, ref IntPtr picon);
    }

    private const uint SHGFI_ICON = 0x000000100;
    private const uint SHGFI_SYSICONINDEX = 0x000004000;
    private const uint SHGFI_LARGEICON = 0x000000000;
    private const uint SHGFI_SMALLICON = 0x000000001;
    private const uint SHGFI_USEFILEATTRIBUTES = 0x000000010;

    // Tailles d'image-list du shell
    private const int SHIL_LARGE = 0;      // 32
    private const int SHIL_SMALL = 1;      // 16
    private const int SHIL_EXTRALARGE = 2; // 48
    private const int SHIL_JUMBO = 4;      // 256
    private const int ILD_TRANSPARENT = 1;

    private static Guid IID_IImageList = new Guid("46EB5926-582E-4017-9FDF-E8998DAA0950");

    public enum IconSize { Small, Large, ExtraLarge, Jumbo }

    private static int ShilFor(IconSize s) => s switch
    {
        IconSize.Small => SHIL_SMALL,
        IconSize.Large => SHIL_LARGE,
        IconSize.ExtraLarge => SHIL_EXTRALARGE,
        _ => SHIL_JUMBO,
    };

    /// <summary>
    /// Renvoie la vraie icône shell d'un chemin (fichier/dossier/lecteur), à la taille
    /// demandée, en BitmapSource WPF. Renvoie null si indisponible (jamais fatal).
    /// </summary>
    public static BitmapSource? GetIcon(string path, IconSize size)
    {
        var shfi = new SHFILEINFO();
        // SYSICONINDEX pour récupérer l'index dans l'image-list système, puis GetIcon à la
        // bonne taille (permet d'obtenir le jumbo 256 px, impossible via SHGFI_ICON seul).
        IntPtr res = SHGetFileInfo(path, 0, ref shfi, (uint)Marshal.SizeOf<SHFILEINFO>(), SHGFI_SYSICONINDEX);
        if (res == IntPtr.Zero)
        {
            return null;
        }
        try
        {
            if (SHGetImageList(ShilFor(size), ref IID_IImageList, out IImageList list) != 0 || list == null)
            {
                return null;
            }
            IntPtr hicon = IntPtr.Zero;
            list.GetIcon(shfi.iIcon, ILD_TRANSPARENT, ref hicon);
            if (hicon == IntPtr.Zero)
            {
                return null;
            }
            try
            {
                var src = Imaging.CreateBitmapSourceFromHIcon(hicon, System.Windows.Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
                src.Freeze();
                return src;
            }
            finally { DestroyIcon(hicon); }
        }
        catch { return null; }
    }
}
