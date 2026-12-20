using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Windows12Screensaver;

/// <summary>Écran de veille "Windows 12" maison (backlog docs/FEATURES.md #91 : "Écran de
/// veille custom (vagues animées)"). Un .scr Windows est un .exe ordinaire renommé qui gère
/// 3 arguments standard (/s plein écran, /p intégration en aperçu dans le Panneau de
/// configuration, /c configuration) — mécanisme natif documenté, aucun patch de binaire.
/// Vagues animées en dégradé Bleu nuit → Violet → Magenta (mêmes teintes que le reste du
/// projet), fermeture sur tout mouvement de souris/touche clavier (comportement standard
/// attendu d'un économiseur d'écran).</summary>
public static class Program
{
    [DllImport("user32.dll")]
    private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("user32.dll")]
    private static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT { public int Left, Top, Right, Bottom; }

    private const int GWL_STYLE = -16;
    private const int WS_CHILD = 0x40000000;

    [STAThread]
    public static void Main(string[] args)
    {
        string mode = "s";
        IntPtr previewHandle = IntPtr.Zero;

        if (args.Length > 0)
        {
            var a0 = args[0].Trim().ToLowerInvariant();
            if (a0.StartsWith("/c") || a0.StartsWith("-c"))
            {
                MessageBox.Show(
                    "Aucune option de configuration disponible pour cet écran de veille.",
                    "Windows 12 - Écran de veille", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (a0.StartsWith("/p") || a0.StartsWith("-p"))
            {
                mode = "p";
                string? handleArg = a0.Length > 2 ? a0.Substring(2).Trim(':', ' ') : (args.Length > 1 ? args[1] : null);
                if (long.TryParse(handleArg, out var h))
                {
                    previewHandle = new IntPtr(h);
                }
            }
        }

        var app = new Application();
        var window = BuildWindow(mode == "p");

        if (mode == "p" && previewHandle != IntPtr.Zero)
        {
            var helper = new System.Windows.Interop.WindowInteropHelper(window);
            window.Show();
            var hwnd = helper.Handle;
            SetWindowLong(hwnd, GWL_STYLE, GetWindowLong(hwnd, GWL_STYLE) | WS_CHILD);
            SetParent(hwnd, previewHandle);
            GetClientRect(previewHandle, out var rect);
            MoveWindow(hwnd, 0, 0, rect.Right - rect.Left, rect.Bottom - rect.Top, true);
            app.Run();
            return;
        }

        // Mode plein écran réel : ferme sur tout mouvement de souris/touche clavier.
        Point? lastMousePos = null;
        window.KeyDown += (_, _) => Application.Current.Shutdown();
        window.MouseDown += (_, _) => Application.Current.Shutdown();
        window.MouseMove += (_, e) =>
        {
            var pos = e.GetPosition(window);
            if (lastMousePos is { } last && (Math.Abs(pos.X - last.X) > 3 || Math.Abs(pos.Y - last.Y) > 3))
            {
                Application.Current.Shutdown();
            }
            lastMousePos ??= pos;
        };
        window.WindowState = WindowState.Maximized;
        window.WindowStyle = WindowStyle.None;
        window.Topmost = true;
        window.Cursor = System.Windows.Input.Cursors.None;
        app.Run(window);
    }

    private static Window BuildWindow(bool isPreview)
    {
        var root = new System.Windows.Controls.Grid
        {
            Background = new SolidColorBrush(Color.FromRgb(0x14, 0x10, 0x1F)),
        };

        var waves = new System.Windows.Controls.Canvas();
        root.Children.Add(waves);

        var window = new Window
        {
            Content = root,
            Width = isPreview ? 200 : SystemParameters.PrimaryScreenWidth,
            Height = isPreview ? 150 : SystemParameters.PrimaryScreenHeight,
            Title = "Windows 12",
        };

        var colors = new[]
        {
            Color.FromRgb(0x3B, 0x4E, 0xE0), // Bleu nuit
            Color.FromRgb(0xA7, 0x8B, 0xFA), // Violet
            Color.FromRgb(0xF4, 0x72, 0xB6), // Magenta
        };

        var paths = new Path[colors.Length];
        for (int i = 0; i < colors.Length; i++)
        {
            var path = new Path
            {
                Fill = new SolidColorBrush(Color.FromArgb(0x55, colors[i].R, colors[i].G, colors[i].B)),
            };
            waves.Children.Add(path);
            paths[i] = path;
        }

        double t = 0;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(40) };
        timer.Tick += (_, _) =>
        {
            t += 0.05;
            double w = window.Width > 0 ? window.Width : (isPreview ? 200 : 1920);
            double h = window.Height > 0 ? window.Height : (isPreview ? 150 : 1080);
            for (int i = 0; i < paths.Length; i++)
            {
                var figure = new PathFigure { StartPoint = new Point(0, h), IsClosed = true };
                var segment = new PolyLineSegment();
                double amplitude = h * 0.08;
                double baseline = h * (0.4 + i * 0.18);
                for (double x = 0; x <= w; x += Math.Max(8, w / 80))
                {
                    double y = baseline + amplitude * Math.Sin((x / w * 4 * Math.PI) + t + i);
                    segment.Points.Add(new Point(x, y));
                }
                segment.Points.Add(new Point(w, h));
                figure.Segments.Add(segment);
                paths[i].Data = new PathGeometry(new[] { figure });
            }
        };
        timer.Start();

        return window;
    }
}
