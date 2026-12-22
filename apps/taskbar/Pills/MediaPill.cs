using System;
using System.Windows;
using System.Windows.Controls;
using Windows.Media.Control;

namespace Taskbar.Pills;

/// <summary>
/// Pilule "en cours de lecture" — contrairement à WeatherPill (données statiques), celle-ci
/// lit la VRAIE session multimédia active de Windows via l'API native System Media
/// Transport Controls (Windows.Media.Control.GlobalSystemMediaTransportControlsSessionManager,
/// disponible depuis Windows 10 1809, utilisée par exemple par la barre de jeu Xbox et de
/// nombreux widgets "now playing" tiers). Titre/artiste + Précédent/Lecture-Pause/Suivant
/// agissent sur la VRAIE lecture en cours (Spotify, navigateur, Media Player...), pas une
/// réimplémentation.
///
/// Demande explicite de FuraxDev (22/12/2026) : visible SEULEMENT quand une lecture est
/// active (pas de pilule vide affichée en permanence) — géré par l'événement
/// <see cref="VisibilityChanged"/>, écouté par Program.cs pour recalculer la disposition
/// (la pilule musique apparaît à l'opposé de la météo).
/// </summary>
public sealed class MediaPill : PillWindow
{
    public event EventHandler? VisibilityChanged;

    private GlobalSystemMediaTransportControlsSessionManager? _manager;
    private GlobalSystemMediaTransportControlsSession? _session;

    private readonly TextBlock _title;
    private readonly TextBlock _artist;
    private readonly Button _playPause;

    public MediaPill()
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Height = 58, VerticalAlignment = VerticalAlignment.Center };
        row.Children.Add(new FrameworkElement { Width = 4 });
        row.Children.Add(new Border { Child = Icons.MusicNote(22), VerticalAlignment = VerticalAlignment.Center });
        row.Children.Add(new FrameworkElement { Width = 8 });

        var textCol = new StackPanel { VerticalAlignment = VerticalAlignment.Center, MaxWidth = 160 };
        _title = Controls.Text("", 13, bold: true);
        _title.TextTrimming = TextTrimming.CharacterEllipsis;
        _artist = Controls.Text("", 11, opacity: 0.65);
        _artist.TextTrimming = TextTrimming.CharacterEllipsis;
        textCol.Children.Add(_title);
        textCol.Children.Add(_artist);
        row.Children.Add(textCol);

        row.Children.Add(Controls.VerticalSeparator());

        row.Children.Add(Controls.IconButton(Icons.SkipPrevious(), "Précédent", async (_, _) =>
        {
            if (_session != null) { try { await _session.TrySkipPreviousAsync(); } catch { } }
        }));
        _playPause = Controls.IconButton(Icons.Play(), "Lecture/Pause", async (_, _) =>
        {
            if (_session != null) { try { await _session.TryTogglePlayPauseAsync(); } catch { } }
        });
        row.Children.Add(_playPause);
        row.Children.Add(Controls.IconButton(Icons.SkipNext(), "Suivant", async (_, _) =>
        {
            if (_session != null) { try { await _session.TrySkipNextAsync(); } catch { } }
        }));

        Content = Controls.PillChrome(row);

        Loaded += async (_, _) => await InitializeAsync();
    }

    /// <summary>
    /// À appeler une fois juste après la construction : crée réellement la fenêtre
    /// (déclenche Loaded, donc l'initialisation SMTC) puis la masque aussitôt — on ne
    /// veut pas qu'elle reste visible tant qu'aucune lecture n'est détectée.
    /// </summary>
    public void ShowThenHideUntilNeeded()
    {
        Show();
        Hide();
    }

    private async System.Threading.Tasks.Task InitializeAsync()
    {
        try
        {
            _manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
            _manager.CurrentSessionChanged += (_, _) => Dispatcher.Invoke(AttachToCurrentSession);
            AttachToCurrentSession();
        }
        catch
        {
            // Non-fatal : API SMTC indisponible (édition/version Windows trop ancienne,
            // service média non démarré) — la pilule reste simplement masquée.
        }
    }

    private void AttachToCurrentSession()
    {
        if (_session != null)
        {
            _session.MediaPropertiesChanged -= OnMediaPropertiesChanged;
            _session.PlaybackInfoChanged -= OnPlaybackInfoChanged;
        }

        _session = _manager?.GetCurrentSession();
        if (_session == null)
        {
            Hide();
            return;
        }

        _session.MediaPropertiesChanged += OnMediaPropertiesChanged;
        _session.PlaybackInfoChanged += OnPlaybackInfoChanged;
        _ = RefreshAsync();
    }

    private void OnMediaPropertiesChanged(GlobalSystemMediaTransportControlsSession sender, MediaPropertiesChangedEventArgs args)
        => Dispatcher.Invoke(() => _ = RefreshAsync());

    private void OnPlaybackInfoChanged(GlobalSystemMediaTransportControlsSession sender, PlaybackInfoChangedEventArgs args)
        => Dispatcher.Invoke(() => _ = RefreshAsync());

    private async System.Threading.Tasks.Task RefreshAsync()
    {
        if (_session == null) { Hide(); return; }

        GlobalSystemMediaTransportControlsSessionMediaProperties props;
        try
        {
            props = await _session.TryGetMediaPropertiesAsync();
        }
        catch
        {
            Hide();
            return;
        }

        var playback = _session.GetPlaybackInfo();
        bool isPlaying = playback?.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
        bool isPaused = playback?.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Paused;

        if (!isPlaying && !isPaused || string.IsNullOrEmpty(props?.Title))
        {
            Hide();
            return;
        }

        _title.Text = props.Title;
        _artist.Text = props.Artist;
        ((Border)_playPause.Content).Child = isPlaying ? Icons.Pause() : Icons.Play();
        Show();
    }

    private new void Show()
    {
        if (!IsVisible)
        {
            base.Show();
            VisibilityChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private new void Hide()
    {
        if (IsVisible)
        {
            base.Hide();
            VisibilityChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
