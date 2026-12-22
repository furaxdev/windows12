using System;
using System.Windows;
using Taskbar.Native;
using Taskbar.Pills;

namespace Taskbar;

/// <summary>
/// Point d'entrée. Cache la vraie barre des tâches au démarrage, affiche les pilules
/// flottantes, la restaure systématiquement à la sortie — y compris en cas d'exception
/// non gérée ou de fermeture forcée (ProcessExit), pour ne JAMAIS laisser l'utilisateur
/// sans barre des tâches du tout si cette appli plante. C'est la garde-fou de sécurité le
/// plus important de tout ce module : mieux vaut un crash visible avec la vraie barre qui
/// revient, qu'un écran sans aucune barre des tâches.
/// </summary>
public static class Program
{
    private static MediaPill? _media;
    private static Window? _weather;
    private static Window? _dock;
    private static Window? _system;

    [STAThread]
    public static void Main()
    {
        AppDomain.CurrentDomain.ProcessExit += (_, _) => NativeMethods.ShowRealTaskbar();
        AppDomain.CurrentDomain.UnhandledException += (_, _) => NativeMethods.ShowRealTaskbar();

        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        app.DispatcherUnhandledException += (_, e) =>
        {
            // Non-fatal pour la session Windows : on restaure la vraie barre puis on
            // laisse l'exception se propager normalement (pas de Handled = true qui
            // masquerait un vrai bug).
            NativeMethods.ShowRealTaskbar();
        };

        NativeMethods.HideRealTaskbar();

        try
        {
            var weather = new WeatherPill();
            var dock = new DockPill();
            var system = new SystemPill();
            var media = new MediaPill();

            _weather = weather;
            _dock = dock;
            _system = system;
            _media = media;

            int loadedCount = 0;
            void OnAnyPillLoaded(object? sender, RoutedEventArgs e)
            {
                loadedCount++;
                if (loadedCount == 3)
                {
                    RelayoutAll();
                }
            }

            weather.Loaded += OnAnyPillLoaded;
            dock.Loaded += OnAnyPillLoaded;
            system.Loaded += OnAnyPillLoaded;
            media.VisibilityChanged += (_, _) => RelayoutAll();

            weather.Show();
            dock.Show();
            system.Show();
            // La pilule musique se montre/masque elle-même selon qu'une lecture est
            // détectée (voir MediaPill) — ici on force juste la création de sa fenêtre
            // (déclenche Loaded -> démarre la détection SMTC) sans l'afficher tout de
            // suite si rien ne joue.
            media.ShowThenHideUntilNeeded();

            app.Run();
        }
        finally
        {
            NativeMethods.ShowRealTaskbar();
        }
    }

    /// <summary>
    /// Positionne les pilules. Le trio Météo/Dock/Système reste groupé et centré, comme
    /// la maquette (docs/VIDEO_ANALYSIS.md, vraie frame extraite de Windows_12.1.mp4 à
    /// ~7:00). La pilule musique, quand une lecture est active, se rajoute à l'opposé de
    /// la météo dans ce groupe — demande explicite de FuraxDev (22/12/2026) : "si la
    /// météo est à gauche, la musique va à droite, et inversement". Le groupe entier
    /// (météo+dock+système+musique si visible) reste centré sur l'écran.
    /// </summary>
    private static void RelayoutAll()
    {
        if (_weather == null || _dock == null || _system == null || _media == null) return;
        if (!_weather.IsLoaded || !_dock.IsLoaded || !_system.IsLoaded) return;

        const double gap = 10;
        const double bottomMargin = 22;

        bool mediaVisible = _media.IsVisible;
        // Météo = premier élément du groupe de base -> donc "à gauche" du groupe. La
        // musique va à l'opposé, c'est-à-dire après le dernier élément du groupe (à droite).
        double totalWidth = _weather.ActualWidth + _dock.ActualWidth + _system.ActualWidth + gap * 2;
        if (mediaVisible)
        {
            totalWidth += _media.ActualWidth + gap;
        }

        double screenWidth = SystemParameters.WorkArea.Width;
        double screenHeight = SystemParameters.WorkArea.Height;

        double maxHeight = Math.Max(_weather.ActualHeight, Math.Max(_dock.ActualHeight, _system.ActualHeight));
        if (mediaVisible) maxHeight = Math.Max(maxHeight, _media.ActualHeight);
        double top = screenHeight - maxHeight - bottomMargin;

        double startX = (screenWidth - totalWidth) / 2;

        _weather.Left = startX;
        _weather.Top = top;

        _dock.Left = _weather.Left + _weather.ActualWidth + gap;
        _dock.Top = top;

        _system.Left = _dock.Left + _dock.ActualWidth + gap;
        _system.Top = top;

        if (mediaVisible)
        {
            _media.Left = _system.Left + _system.ActualWidth + gap;
            _media.Top = top;
        }
    }
}
