using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Shell;

namespace Windows12Files;

/// <summary>
/// "File explorer" Windows 12 — reproduction fidèle de la frame à 06:44 de Windows_12.1.mp4
/// (layout/couleurs mesurés sur la vidéo). Fenêtre acrylic native (DWM) + vraies icônes du
/// shell Windows chargées au runtime depuis la machine (voir Native.cs) — aucun asset
/// Microsoft embarqué. Vue par défaut = "Quick access" exactement comme la vidéo.
/// </summary>
public static class Program
{
    [STAThread]
    public static void Main()
    {
        var app = new Application();
        app.Run(new MainWindow());
    }
}

public sealed class MainWindow : Window
{
    public MainWindow()
    {
        Title = "File explorer";
        // Dimensions relevées sur la vidéo (frame 06:44) : fenêtre de 1196×790 px dans un cadre
        // 1920×1080, centrée horizontalement (origine x≈362), haut à y≈124. On reproduit ça
        // exactement pour permettre un calque pixel-à-pixel avec la vidéo sur un écran 1920×1080.
        Width = 1196; Height = 790;
        MinWidth = 860; MinHeight = 560;
        WindowStartupLocation = WindowStartupLocation.Manual;
        Loaded += (_, _) =>
        {
            double sw = SystemParameters.PrimaryScreenWidth, sh = SystemParameters.PrimaryScreenHeight;
            if (System.Math.Abs(sw - 1920) < 2 && System.Math.Abs(sh - 1080) < 2)
            {
                Left = (sw - Width) / 2;   // centrage horizontal → x≈362 comme la vidéo
                Top = 124;                 // haut exact de la vidéo
            }
            else { Left = System.Math.Max(0, (sw - Width) / 2); Top = System.Math.Max(0, (sh - Height) / 2); }
        };
        WindowStyle = WindowStyle.None;
        Background = Brushes.Transparent; // laisse l'acrylic DWM transparaître
        Foreground = Theme.Text;
        FontFamily = new FontFamily("Segoe UI Variable, Segoe UI, sans-serif");
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Ideal);

        var chrome = new WindowChrome
        {
            CaptionHeight = 84,
            CornerRadius = new CornerRadius(0),
            GlassFrameThickness = new Thickness(-1), // "sheet of glass" → l'acrylic DWM remplit
            ResizeBorderThickness = new Thickness(6),
            UseAeroCaptionButtons = false,
        };
        WindowChrome.SetWindowChrome(this, chrome);

        SourceInitialized += (_, _) => Native.ApplyAcrylic(new WindowInteropHelper(this).Handle);

        Content = BuildRoot();
    }

    // ------------------------------------------------------------------ Racine
    private UIElement BuildRoot()
    {
        // Teinte violette translucide par-dessus l'acrylic (le wallpaper transparaît dessous).
        // Structure relevée sur la vidéo : titlebar pleine largeur, puis la sidebar démarre
        // JUSTE sous la titlebar (pleine hauteur) tandis que la toolbar n'est QUE au-dessus
        // de la carte principale, dans la colonne de droite. (Avant la toolbar était pleine
        // largeur et poussait toute la sidebar ~54 px trop bas.)
        var root = new Grid { Background = Tint() };
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(86) });   // titlebar (centre y≈43)
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // body

        var tb = BuildTitleBar(); Grid.SetRow(tb, 0); root.Children.Add(tb);
        var body = BuildBody(); Grid.SetRow(body, 1); root.Children.Add(body);
        return root;
    }

    private static Brush Tint()
    {
        var g = new RadialGradientBrush { GradientOrigin = new Point(0.12, 1.1), Center = new Point(0.12, 1.1), RadiusX = 1.2, RadiusY = 1.2 };
        g.GradientStops.Add(new GradientStop(Color.FromArgb(0xC8, 0x3A, 0x15, 0x40), 0));
        g.GradientStops.Add(new GradientStop(Color.FromArgb(0xD2, 0x1C, 0x11, 0x36), 0.5));
        g.GradientStops.Add(new GradientStop(Color.FromArgb(0xDC, 0x0C, 0x0A, 0x24), 1));
        return g;
    }

    // ------------------------------------------------------------------ Titlebar
    private UIElement BuildTitleBar()
    {
        var grid = new Grid { Margin = new Thickness(10, 6, 6, 0) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });        // left controls
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // tabs
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });        // window btns

        // --- Groupe gauche : hamburger, dossier + "File explorer", loupe ---
        var left = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        left.Children.Add(HitBtn(Img("menu", 20, Glyph.Menu), "Menu"));
        var folder = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 0, 0) };
        folder.Children.Add(new ContentControl { Content = Img("folder-title", 22), VerticalAlignment = VerticalAlignment.Center });
        folder.Children.Add(Lbl("File explorer", 13.5, Theme.Text, new Thickness(8, 0, 0, 0)));
        left.Children.Add(folder);
        left.Children.Add(HitBtn(Img("search", 18, Glyph.Search), "Rechercher", new Thickness(10, 0, 0, 0)));
        Grid.SetColumn(left, 0); grid.Children.Add(left);

        // --- Onglets ---
        // Décalé vers la droite pour coller à la position de l'onglet dans la vidéo (≈ x local 326).
        var tabs = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(121, 0, 0, 0) };
        tabs.Children.Add(ActiveTab("Quick access"));
        tabs.Children.Add(HitBtn(Img("new-tab", 18, Glyph.Plus), "Nouvel onglet", new Thickness(6, 0, 0, 0)));
        tabs.Children.Add(HitBtn(Img("tab-close", 16, Glyph.Close), "Fermer l'onglet", new Thickness(2, 0, 0, 0)));
        Grid.SetColumn(tabs, 1); grid.Children.Add(tabs);

        // --- Boutons fenêtre ---
        var win = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Top };
        win.Children.Add(WinBtn("win-min", Glyph.WinMin, () => WindowState = WindowState.Minimized));
        win.Children.Add(WinBtn("win-max", Glyph.WinMax, () => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized));
        win.Children.Add(WinBtn("win-close", Glyph.WinClose, Close, danger: true));
        Grid.SetColumn(win, 2); grid.Children.Add(win);

        return grid;
    }

    private UIElement ActiveTab(string text)
    {
        var b = new Border
        {
            Background = Theme.ActiveTab(),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(12, 7, 12, 7),
            Height = 36,
            VerticalAlignment = VerticalAlignment.Center,
        };
        WindowChrome.SetIsHitTestVisibleInChrome(b, true);
        var row = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        row.Children.Add(Img("star", 16));
        row.Children.Add(Lbl(text, 13, Theme.Text, new Thickness(8, 0, 0, 0)));
        b.Child = row;
        return b;
    }

    // ------------------------------------------------------------------ Toolbar
    private UIElement BuildToolbar()
    {
        // Dans la colonne de droite : aligné sur le contenu de la carte principale.
        var bar = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 0, 0) };
        bar.Children.Add(ToolButton("new-folder", Glyph.NewFolder, "New folder", withChevron: true));
        bar.Children.Add(Sep());
        bar.Children.Add(ToolIcon("cut", Glyph.Cut, "Couper"));
        bar.Children.Add(ToolIcon("copy", Glyph.Copy, "Copier"));
        bar.Children.Add(ToolIcon("paste", Glyph.Paste, "Coller"));
        bar.Children.Add(ToolIcon("rename", Glyph.Rename, "Renommer"));
        bar.Children.Add(ToolIcon("share", Glyph.Share, "Partager"));
        bar.Children.Add(ToolIcon("delete", Glyph.Delete, "Supprimer"));
        bar.Children.Add(Sep());
        bar.Children.Add(ToolButton("sort-by", Glyph.Sort, "Sort by", withChevron: true));
        bar.Children.Add(ToolButton("view", Glyph.View, "View", withChevron: true));
        bar.Children.Add(ToolIcon("more", Glyph.More, "Plus"));
        return bar;
    }

    private UIElement Sep() => new Border { Width = 1, Height = 22, Background = Theme.CardBorder, Margin = new Thickness(8, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };

    // ------------------------------------------------------------------ Body
    private UIElement BuildBody()
    {
        var grid = new Grid { Margin = new Thickness(20, 8, 16, 16) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(250) }); // sidebar (cf. vidéo ~266)
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(36) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var side = BuildSidebar(); Grid.SetColumn(side, 0); grid.Children.Add(side);

        // Colonne de droite = toolbar (en haut) + carte principale (dessous).
        var right = new Grid();
        right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(54) }); // toolbar (centre y≈111)
        right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var tool = BuildToolbar(); Grid.SetRow(tool, 0); right.Children.Add(tool);
        var main = BuildMain(); Grid.SetRow(main, 1); right.Children.Add(main);
        Grid.SetColumn(right, 2); grid.Children.Add(right);
        return grid;
    }

    private UIElement BuildSidebar()
    {
        var stack = new Grid();
        stack.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // nav card
        stack.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // tags card
        stack.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // disk

        // Carte nav
        var nav = new StackPanel();
        nav.Children.Add(NavHeader(Img("pin", 18), "Pinned Files"));
        nav.Children.Add(NavItem(Img("star", 18), "Quick Access", selected: true, chevron: true));
        nav.Children.Add(NavItem(Img("cloud", 18), "OneDrive"));
        nav.Children.Add(NavItem(Img("this-pc", 18), "This PC"));
        nav.Children.Add(NavItem(Img("recycle-bin", 18), "Recycle Bin"));
        var navCard = Card(nav, new Thickness(28, 13, 10, 8));
        Grid.SetRow(navCard, 0); stack.Children.Add(navCard);

        // Carte tags
        var tags = new StackPanel();
        tags.Children.Add(NavHeader(Img("tag", 18), "Tags"));
        // Pastilles échantillonnées pixel par pixel sur la vidéo (frame 06:44).
        AddTag(tags, "#D2222B", "Red"); AddTag(tags, "#0F78C8", "Blue"); AddTag(tags, "#F1DF3B", "Yellow");
        AddTag(tags, "#37B88E", "Green"); AddTag(tags, "#DE7E40", "Orange"); AddTag(tags, "#7A33A0", "Purple");
        AddTag(tags, "#E8469A", "Pink");
        var tagCard = Card(tags, new Thickness(28, 8, 10, 8)); tagCard.Margin = new Thickness(0, 41, 0, 0);
        Grid.SetRow(tagCard, 1); stack.Children.Add(tagCard);

        // Disque
        var disk = BuildDisk(); Grid.SetRow(disk, 2); stack.Children.Add(disk);
        return stack;
    }

    private UIElement BuildDisk()
    {
        string label = "Local Disk (C:)", sub = "";
        double frac = 0.03;
        try
        {
            var c = new DriveInfo("C");
            if (c.IsReady)
            {
                double freeGb = c.AvailableFreeSpace / 1e9, totalGb = c.TotalSize / 1e9;
                label = string.IsNullOrEmpty(c.VolumeLabel) ? "Local Disk (C:)" : $"{c.VolumeLabel} (C:)";
                sub = $"{freeGb:0.#} GB free of {totalGb:0} GB";
                frac = totalGb > 0 ? 1.0 - (freeGb / totalGb) : 0.03;
            }
        }
        catch { sub = "14.6 GB free of 500 GB"; }

        _ = frac; // la vidéo n'affiche PAS de barre de capacité, seulement icône + 2 lignes de texte
        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(10, 16, 6, 24) };
        row.Children.Add(Img("drive", 26));
        var col = new StackPanel { Margin = new Thickness(12, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
        col.Children.Add(Lbl(label, 12.5, Theme.Text));
        col.Children.Add(Lbl(sub, 11, Theme.TextMuted, new Thickness(0, 3, 0, 0)));
        row.Children.Add(col);
        return row;
    }

    private UIElement BuildMain()
    {
        var card = new Border { Background = Theme.Card, BorderBrush = Theme.CardBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(14) };
        var grid = new Grid { Margin = new Thickness(42, 22, 12, 10) };
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // breadcrumb + search
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // contenu
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // footer

        grid.Children.Add(BuildBreadcrumb());
        var content = BuildContent(); Grid.SetRow(content, 1); grid.Children.Add(content);
        var footer = BuildFooter(); Grid.SetRow(footer, 2); grid.Children.Add(footer);

        card.Child = grid;
        return card;
    }

    private UIElement BuildBreadcrumb()
    {
        var grid = new Grid { Margin = new Thickness(0, 4, 0, 0) }; // +4 bas (calage vidéo)
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(330) });

        var nav = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        nav.Children.Add(RoundIcon("back", Glyph.Back)); nav.Children.Add(RoundIcon("forward", Glyph.Fwd));
        nav.Children.Add(RoundIcon("chev-down", Glyph.ChevDown)); nav.Children.Add(RoundIcon("up", Glyph.Up, new Thickness(6, 0, 0, 0)));
        nav.Children.Add(Img("star", 16)); nav.Children.Add(Lbl("Quick access", 13, Theme.Text, new Thickness(8, 0, 6, 0)));
        nav.Children.Add(IconLines(Glyph.ChevRight));
        Grid.SetColumn(nav, 0); grid.Children.Add(nav);

        var pill = new Border { Background = Theme.SearchPill, CornerRadius = new CornerRadius(18), Height = 36, BorderBrush = Theme.CardBorder, BorderThickness = new Thickness(1), VerticalAlignment = VerticalAlignment.Center };
        var pr = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(14, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
        pr.Children.Add(Img("search", 18, Glyph.Search));
        pr.Children.Add(Lbl("Search anything", 12.5, Theme.TextMuted, new Thickness(8, 0, 0, 0)));
        pill.Child = pr;
        Grid.SetColumn(pill, 1); grid.Children.Add(pill);
        return grid;
    }

    private UIElement BuildContent()
    {
        // Espacements relevés sur la vidéo : la carte principale respire beaucoup plus que
        // dans ma v1 (titre→section ≈ 77 px, section→tuiles ≈ 25 px, tuiles→Recent large).
        var sv = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Margin = new Thickness(0, 20, 0, 0) };
        var col = new StackPanel();

        col.Children.Add(Lbl("Quick access", 24, Theme.Text, new Thickness(2, 6, 0, 54), bold: true));

        // Section Pinned Files
        col.Children.Add(SectionHeader(Img("pin", 18), "Pinned Files", collapsible: true));

        var tiles = new WrapPanel { Margin = new Thickness(0, 26, 0, 0) };
        tiles.Children.Add(Tile("Desktop", "desktop", Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "#3B82F6"));
        tiles.Children.Add(Tile("Documents", "documents", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "#2DD4BF"));
        tiles.Children.Add(Tile("Downloads", "downloads", System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"), "#34D399"));
        tiles.Children.Add(Tile("Music", "music", Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), "#F472B6"));
        tiles.Children.Add(Tile("Pictures", "pictures", Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "#A78BFA"));
        tiles.Children.Add(Tile("Videos", "videos", Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "#8B5CF6"));
        col.Children.Add(tiles);

        // Section Recent files
        var recent = SectionHeader(Img("recent", 18), "Recent files", collapsible: false);
        recent.Margin = new Thickness(0, 48, 0, 0);
        col.Children.Add(recent);

        sv.Content = col;
        return sv;
    }

    private UIElement BuildFooter()
    {
        var grid = new Grid { Margin = new Thickness(0, 8, 0, 0) };
        grid.Children.Add(Lbl("6 items", 11.5, Theme.TextMuted, default, false, HorizontalAlignment.Left));
        var views = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        views.Children.Add(IconLines(Glyph.ViewList)); views.Children.Add(IconLines(Glyph.ViewGrid, new Thickness(10, 0, 0, 0)));
        grid.Children.Add(views);
        return grid;
    }

    // ------------------------------------------------------------------ Tuile dossier
    private UIElement Tile(string name, string iconName, string path, string fallbackHex)
    {
        // 122 de large + 13 de marge = pas de ~135 → les 6 tuiles tiennent sur une seule ligne (cf. vidéo).
        var tile = new Border { Background = Theme.Tile, CornerRadius = new CornerRadius(12), Width = 122, Height = 132, Margin = new Thickness(0, 0, 13, 0), Cursor = Cursors.Hand };
        var col = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };

        // Priorité : icône exacte de la vidéo (AR 4789) embarquée ; sinon vraie icône shell
        // Windows au runtime ; sinon glyphe de dossier coloré (ex. build/exécution hors Windows).
        FrameworkElement icon;
        if (LoadIcon(iconName) != null)
        {
            icon = Img(iconName, 64);
        }
        else
        {
            var real = Native.GetIcon(path, Native.IconSize.Jumbo);
            if (real != null)
            {
                icon = new Image { Source = real, Width = 56, Height = 56, Stretch = Stretch.Uniform };
                RenderOptions.SetBitmapScalingMode(icon, BitmapScalingMode.HighQuality);
            }
            else
            {
                icon = Glyphs.FolderColored(Theme.Hex(fallbackHex), 56);
            }
        }
        col.Children.Add(icon);
        col.Children.Add(Lbl(name, 12.5, Theme.Text, new Thickness(0, 10, 0, 0), false, HorizontalAlignment.Center));
        tile.Child = col;

        tile.MouseEnter += (_, _) => tile.Background = Theme.TileHover;
        tile.MouseLeave += (_, _) => tile.Background = Theme.Tile;
        tile.MouseLeftButtonUp += (_, _) => OpenPath(path);
        return tile;
    }

    private static void OpenPath(string path)
    {
        try { if (Directory.Exists(path)) Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true }); }
        catch { /* non fatal */ }
    }

    // ------------------------------------------------------------------ Helpers UI
    private static TextBlock Lbl(string t, double size, Brush brush, Thickness margin = default, bool bold = false, HorizontalAlignment ha = HorizontalAlignment.Left)
        => new TextBlock { Text = t, FontSize = size, Foreground = brush, Margin = margin, FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = ha };

    private Border Card(UIElement child, Thickness pad)
        => new Border { Background = Theme.Card, BorderBrush = Theme.CardBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = pad, Child = child };

    private UIElement NavHeader(UIElement icon, string text)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 4, 0, 8) };
        row.Children.Add(icon); row.Children.Add(Lbl(text, 13, Theme.Text, new Thickness(8, 0, 0, 0), bold: true));
        return row;
    }

    private UIElement NavItem(UIElement icon, string text, bool selected = false, bool chevron = false)
    {
        var b = new Border { CornerRadius = new CornerRadius(8), Padding = new Thickness(8, 10, 8, 10), Margin = new Thickness(0, 1, 0, 1), Background = selected ? Theme.NavSel : Brushes.Transparent, Cursor = Cursors.Hand };
        var grid = new Grid();
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        row.Children.Add(icon); row.Children.Add(Lbl(text, 12.5, Theme.Text, new Thickness(10, 0, 0, 0)));
        grid.Children.Add(row);
        if (chevron) { var cv = IconLines(Glyph.ChevDown); cv.HorizontalAlignment = HorizontalAlignment.Right; grid.Children.Add(cv); }
        b.Child = grid;
        if (selected)
        {
            var wrap = new Grid();
            wrap.Children.Add(new Border { Width = 3, Height = 18, CornerRadius = new CornerRadius(2), Background = Theme.Violet, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(-4, 0, 0, 0) });
            wrap.Children.Add(b);
            return wrap;
        }
        if (!selected) { b.MouseEnter += (_, _) => b.Background = Theme.NavSel; b.MouseLeave += (_, _) => b.Background = Brushes.Transparent; }
        return b;
    }

    private void AddTag(Panel host, string hex, string name)
    {
        var b = new Border { CornerRadius = new CornerRadius(8), Padding = new Thickness(8, 10, 8, 10), Margin = new Thickness(0, 1, 0, 1), Cursor = Cursors.Hand };
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        row.Children.Add(new Ellipse { Width = 12, Height = 12, Fill = Theme.Solid(hex), VerticalAlignment = VerticalAlignment.Center });
        row.Children.Add(Lbl(name, 12.5, Theme.Text, new Thickness(10, 0, 0, 0)));
        b.Child = row;
        b.MouseEnter += (_, _) => b.Background = Theme.NavSel; b.MouseLeave += (_, _) => b.Background = Brushes.Transparent;
        host.Children.Add(b);
    }

    private FrameworkElement SectionHeader(UIElement icon, string text, bool collapsible)
    {
        var grid = new Grid();
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        row.Children.Add(icon); row.Children.Add(Lbl(text, 15, Theme.Text, new Thickness(10, 0, 0, 0), bold: true));
        grid.Children.Add(row);
        if (collapsible) { var cv = IconLines(Glyph.ChevUp); cv.HorizontalAlignment = HorizontalAlignment.Right; cv.VerticalAlignment = VerticalAlignment.Center; grid.Children.Add(cv); }
        return grid;
    }

    private UIElement ToolButton(string icon, string glyph, string text, bool withChevron)
    {
        var b = new Border { CornerRadius = new CornerRadius(7), Padding = new Thickness(9, 6, 9, 6), Margin = new Thickness(2, 0, 2, 0), Cursor = Cursors.Hand };
        WindowChrome.SetIsHitTestVisibleInChrome(b, true);
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        row.Children.Add(Img(icon, 18, glyph));
        row.Children.Add(Lbl(text, 12.5, Theme.Text, new Thickness(8, 0, withChevron ? 6 : 0, 0)));
        if (withChevron) row.Children.Add(IconLines(Glyph.ChevDown));
        b.Child = row;
        b.MouseEnter += (_, _) => b.Background = Theme.NavSel; b.MouseLeave += (_, _) => b.Background = Brushes.Transparent;
        return b;
    }

    private UIElement ToolIcon(string icon, string glyph, string tip)
    {
        var b = new Border { CornerRadius = new CornerRadius(7), Padding = new Thickness(8), Margin = new Thickness(1, 0, 1, 0), Cursor = Cursors.Hand, ToolTip = tip };
        b.Child = Img(icon, 18, glyph);
        b.MouseEnter += (_, _) => b.Background = Theme.NavSel; b.MouseLeave += (_, _) => b.Background = Brushes.Transparent;
        return b;
    }

    private UIElement RoundIcon(string icon, string glyph, Thickness margin = default)
    {
        var b = new Border { Width = 30, Height = 30, CornerRadius = new CornerRadius(15), Margin = margin, Cursor = Cursors.Hand };
        b.Child = Img(icon, 18, glyph);
        b.MouseEnter += (_, _) => b.Background = Theme.NavSel; b.MouseLeave += (_, _) => b.Background = Brushes.Transparent;
        return b;
    }

    private UIElement HitBtn(UIElement content, string tip, Thickness margin = default)
    {
        var b = new Border { CornerRadius = new CornerRadius(7), Padding = new Thickness(8), Margin = margin, Cursor = Cursors.Hand, ToolTip = tip, Child = content };
        WindowChrome.SetIsHitTestVisibleInChrome(b, true);
        b.MouseEnter += (_, _) => b.Background = Theme.NavSel; b.MouseLeave += (_, _) => b.Background = Brushes.Transparent;
        return b;
    }

    private UIElement WinBtn(string icon, string glyph, Action onClick, bool danger = false)
    {
        var b = new Border { Width = 44, Height = 40, Cursor = Cursors.Hand };
        WindowChrome.SetIsHitTestVisibleInChrome(b, true);
        b.Child = Img(icon, 16, glyph);
        b.MouseEnter += (_, _) => b.Background = danger ? Theme.Solid("#E81123") : Theme.NavSel;
        b.MouseLeave += (_, _) => b.Background = Brushes.Transparent;
        b.MouseLeftButtonUp += (_, _) => onClick();
        return b;
    }

    // ------------------------------------------------------------------ Icônes embarquées (vidéo AR 4789)
    private static readonly Dictionary<string, BitmapImage?> _iconCache = new();

    private static BitmapImage? LoadIcon(string name)
    {
        if (_iconCache.TryGetValue(name, out var cached)) return cached;
        BitmapImage? bmp = null;
        try
        {
            using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream($"icon.{name}.png");
            if (s != null)
            {
                bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.StreamSource = s;
                bmp.EndInit();
                bmp.Freeze();
            }
        }
        catch { bmp = null; }
        _iconCache[name] = bmp;
        return bmp;
    }

    /// <summary>Icône PNG embarquée (extraite de la vidéo), repli sur un glyphe vectoriel si absente.</summary>
    private FrameworkElement Img(string name, double size, string? fallbackGlyph = null, Thickness margin = default)
    {
        var b = LoadIcon(name);
        if (b != null)
        {
            var img = new Image { Source = b, Width = size, Height = size, Stretch = Stretch.Uniform, Margin = margin, VerticalAlignment = VerticalAlignment.Center };
            RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
            return img;
        }
        if (fallbackGlyph != null) return IconLines(fallbackGlyph, margin);
        return new System.Windows.Shapes.Rectangle { Width = size, Height = size, Fill = Brushes.Transparent, Margin = margin };
    }

    // dessine une icône "trait" monochrome depuis des données de path (voir Glyph)
    private FrameworkElement IconLines(string data, Thickness margin = default)
    {
        return new System.Windows.Shapes.Path { Data = Geometry.Parse(data), Stroke = Theme.Text, StrokeThickness = 1.6, StrokeEndLineCap = PenLineCap.Round, StrokeStartLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round, Stretch = Stretch.Uniform, Width = 18, Height = 18, Margin = margin, VerticalAlignment = VerticalAlignment.Center };
    }
}
