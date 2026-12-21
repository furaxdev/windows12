using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace FuraxSettings;

/// <summary>
/// Constructeurs d'éléments de la fenêtre « Settings » : barre de titre (≡ ⚙ Settings + onglet
/// central en dégradé + boutons fenêtre), barre latérale (profil, recherche, 11 catégories),
/// lignes de réglage et icônes (police Segoe MDL2 Assets, comme les icônes filaires de la vidéo).
/// </summary>
internal static class Chrome
{
    private static readonly FontFamily IconFont = new("Segoe MDL2 Assets");
    private static readonly FontFamily EmojiFont = new("Segoe UI Emoji");

    /// <summary>Les catégories de la barre latérale, dans l'ordre exact de la vidéo (frame 456 s).</summary>
    public static readonly (string Key, string Emoji, string Label)[] NavItems =
    {
        ("system", "🖥️", "System"),
        ("bluetooth", "📡", "Bluetooth & devices"),
        ("network", "🌐", "Network & Internet"),
        ("personalization", "🎨", "Personalization"),
        ("apps", "🧩", "Apps"),
        ("accounts", "👤", "Accounts"),
        ("time", "🕒", "Time & language"),
        ("gaming", "🎮", "Gaming"),
        ("accessibility", "♿", "Accessibility"),
        ("privacy", "🛡️", "Privacy & security"),
        ("update", "🔄", "Windows Update"),
        ("about", "ℹ️", "About Furax"),
    };

    // ------------------------------------------------------------------ icônes

    public static TextBlock Glyph(string code, double size, Brush? brush = null) => new()
    {
        Text = char.ConvertFromUtf32(Convert.ToInt32(code, 16)),
        FontFamily = IconFont,
        FontSize = size,
        Foreground = brush ?? Theme.Glyph,
        VerticalAlignment = VerticalAlignment.Center,
        HorizontalAlignment = HorizontalAlignment.Center,
    };

    public static TextBlock Emoji(string emoji, double size) => new()
    {
        Text = emoji,
        FontFamily = EmojiFont,
        FontSize = size,
        VerticalAlignment = VerticalAlignment.Center,
        HorizontalAlignment = HorizontalAlignment.Center,
    };

    // ------------------------------------------------------------------ barre de titre

    public static FrameworkElement TopBar(Window w)
    {
        var bar = new Grid { Height = 48, Background = Brushes.Transparent };
        bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        // Drag de la fenêtre + double-clic = agrandir/restaurer
        bar.MouseLeftButtonDown += (_, e) =>
        {
            if (e.ClickCount == 2) { ToggleMaximize(w); return; }
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                try { w.DragMove(); } catch { /* déjà relâché */ }
            }
        };

        // ---- gauche : ≡ ⚙ Settings ----
        var left = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(18, 0, 0, 0) };
        left.Children.Add(Glyph("E700", 17));
        left.Children.Add(new Border { Width = 16 });
        left.Children.Add(Glyph("E713", 16));
        left.Children.Add(new Border { Width = 8 });
        left.Children.Add(new TextBlock { Text = "Settings", FontSize = 14, Foreground = Theme.Text, VerticalAlignment = VerticalAlignment.Center });
        Grid.SetColumn(left, 0);
        bar.Children.Add(left);

        // ---- centre : onglet « ⚙ Settings  + » en dégradé + × ----
        var center = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };

        var tab = new Border
        {
            Height = 30,
            Width = 330,
            CornerRadius = new CornerRadius(8),
            Background = Theme.TabGradient(),
        };
        var tabGrid = new Grid();
        tabGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        tabGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        tabGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var tabLeft = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0) };
        tabLeft.Children.Add(Glyph("E713", 13, Brushes.White));
        tabLeft.Children.Add(new Border { Width = 8 });
        tabLeft.Children.Add(new TextBlock { Text = "Settings", FontSize = 13, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center });
        tabGrid.Children.Add(tabLeft);

        var plus = Glyph("E710", 14, Brushes.White);
        plus.HorizontalAlignment = HorizontalAlignment.Right;
        plus.Margin = new Thickness(0, 0, 12, 0);
        plus.Cursor = Cursors.Hand;
        Grid.SetColumn(plus, 2);
        tabGrid.Children.Add(plus);
        tab.Child = tabGrid;
        center.Children.Add(tab);

        var tabClose = Glyph("E8BB", 10, Theme.Glyph);
        tabClose.Margin = new Thickness(10, 0, 0, 0);
        tabClose.Cursor = Cursors.Hand;
        tabClose.MouseLeftButtonUp += (_, _) => w.Close();
        center.Children.Add(tabClose);

        Grid.SetColumn(center, 1);
        bar.Children.Add(center);

        // ---- droite : −  □  × ----
        var right = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
        right.Children.Add(WindowButton("E921", () => w.WindowState = WindowState.Minimized));
        right.Children.Add(WindowButton("E922", () => ToggleMaximize(w)));
        right.Children.Add(WindowButton("E8BB", () => w.Close()));
        Grid.SetColumn(right, 2);
        bar.Children.Add(right);

        return bar;
    }

    private static Border WindowButton(string glyph, Action onClick)
    {
        var b = new Border
        {
            Width = 40,
            Height = 30,
            CornerRadius = new CornerRadius(6),
            Background = Brushes.Transparent,
            Cursor = Cursors.Hand,
            Child = Glyph(glyph, 11),
        };
        b.MouseEnter += (_, _) => b.Background = Theme.NavHover;
        b.MouseLeave += (_, _) => b.Background = Brushes.Transparent;
        b.MouseLeftButtonUp += (_, _) => onClick();
        return b;
    }

    private static void ToggleMaximize(Window w)
    {
        if (w.WindowState == WindowState.Maximized)
        {
            w.WindowState = WindowState.Normal;
        }
        else
        {
            // la fenêtre est sans bord : on prend tout l'écran de travail
            w.WindowState = WindowState.Normal;
            var wa = SystemParameters.WorkArea;
            w.Left = wa.Left;
            w.Top = wa.Top;
            w.Width = wa.Width;
            w.Height = wa.Height;
        }
    }

    // ------------------------------------------------------------------ barre latérale

    public static FrameworkElement Sidebar()
    {
        var panel = new StackPanel { Margin = new Thickness(16, 4, 8, 0) };

        // ---- profil : avatar 🌻 + nom + « … » ----
        var profile = new Grid { Margin = new Thickness(6, 6, 0, 16) };
        profile.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(50) });
        profile.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        profile.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var avatar = new Border
        {
            Width = 42,
            Height = 42,
            CornerRadius = new CornerRadius(21),
            Background = new RadialGradientBrush(Theme.Hex("#FFD36E"), Theme.Hex("#F26430")),
            Child = Emoji("🌻", 20),
        };
        profile.Children.Add(avatar);

        var names = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
        names.Children.Add(new TextBlock { Text = Environment.UserName, FontSize = 19, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text });
        names.Children.Add(new TextBlock { Text = "Local account", FontSize = 11, Foreground = Theme.TextMuted, Margin = new Thickness(0, 1, 0, 0) });
        Grid.SetColumn(names, 1);
        profile.Children.Add(names);

        var menu = Glyph("E712", 14, Theme.Chevron);
        Grid.SetColumn(menu, 2);
        profile.Children.Add(menu);
        panel.Children.Add(profile);

        // ---- recherche « Search anything » ----
        var search = new Border
        {
            Height = 36,
            CornerRadius = new CornerRadius(10),
            Background = Theme.SearchBg,
            BorderBrush = Theme.SearchBorder,
            BorderThickness = new Thickness(1),
            Margin = new Thickness(0, 0, 0, 14),
        };
        var sg = new Grid();
        sg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        sg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var mag = Glyph("E721", 14, Theme.Text);
        mag.Margin = new Thickness(12, 0, 8, 0);
        sg.Children.Add(mag);
        var box = new TextBox
        {
            BorderThickness = new Thickness(0),
            Background = Brushes.Transparent,
            Foreground = Theme.Text,
            CaretBrush = Theme.Text,
            FontSize = 13,
            VerticalContentAlignment = VerticalAlignment.Center,
        };
        var placeholder = new TextBlock
        {
            Text = "Search anything",
            FontSize = 13,
            Foreground = Theme.TextMuted,
            VerticalAlignment = VerticalAlignment.Center,
            IsHitTestVisible = false,
        };
        box.TextChanged += (_, _) => placeholder.Visibility = box.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        Grid.SetColumn(box, 1);
        sg.Children.Add(box);
        Grid.SetColumn(placeholder, 1);
        sg.Children.Add(placeholder);
        search.Child = sg;
        panel.Children.Add(search);

        // ---- catégories ----
        foreach (var item in NavItems)
        {
            panel.Children.Add(NavItem(item.Key, item.Emoji, item.Label, Program.CurrentPage == item.Key));
        }

        return panel;
    }

    private static FrameworkElement NavItem(string key, string emoji, string label, bool selected)
    {
        var b = new Border
        {
            Height = 37,
            CornerRadius = new CornerRadius(8),
            Background = selected ? Theme.NavSelected : Brushes.Transparent,
            Cursor = Cursors.Hand,
            Margin = new Thickness(0, 0, 0, 2),
        };
        var g = new Grid();
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(4) });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(34) });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        if (selected)
        {
            var bar = new Border
            {
                Width = 3,
                Height = 18,
                CornerRadius = new CornerRadius(2),
                Background = Theme.NavBar,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
            };
            Grid.SetColumn(bar, 0);
            g.Children.Add(bar);
        }

        var ic = Emoji(emoji, 14);
        Grid.SetColumn(ic, 1);
        g.Children.Add(ic);

        var txt = new TextBlock { Text = label, FontSize = 13, Foreground = Theme.Text, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(txt, 2);
        g.Children.Add(txt);

        b.Child = g;
        if (!selected)
        {
            b.MouseEnter += (_, _) => b.Background = Theme.NavHover;
            b.MouseLeave += (_, _) => b.Background = Brushes.Transparent;
        }
        b.MouseLeftButtonUp += (_, _) => Program.Navigate(key);
        return b;
    }

    // ------------------------------------------------------------------ contenu

    public static TextBlock PageTitle(string text) => new()
    {
        Text = text,
        FontSize = 30,
        FontWeight = FontWeights.SemiBold,
        Foreground = Theme.Text,
        Margin = new Thickness(0, 0, 0, 14),
    };

    public static Border Card(double padding = 16, double marginBottom = 12) => new()
    {
        CornerRadius = new CornerRadius(14),
        Background = Theme.Row,
        BorderBrush = Theme.RowBorder,
        BorderThickness = new Thickness(1),
        Padding = new Thickness(padding),
        Margin = new Thickness(0, 0, 0, marginBottom),
    };

    /// <summary>Ligne de réglage : icône filaire à gauche, titre + sous-titre, chevron à droite.</summary>
    public static Border Row(string icon, string title, string subtitle, Action? onClick = null, bool chevron = true, UIElement? right = null)
    {
        var b = new Border
        {
            CornerRadius = new CornerRadius(14),
            Background = Theme.Row,
            BorderBrush = Theme.RowBorder,
            BorderThickness = new Thickness(1),
            Padding = new Thickness(16, 11, 14, 11),
            Margin = new Thickness(0, 0, 0, 10),
            Cursor = onClick != null ? Cursors.Hand : Cursors.Arrow,
        };
        var g = new Grid();
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(46) });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var ic = Glyph(icon, 21, Theme.Glyph);
        ic.HorizontalAlignment = HorizontalAlignment.Left;
        g.Children.Add(ic);

        var st = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        st.Children.Add(new TextBlock { Text = title, FontSize = 16, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text });
        st.Children.Add(new TextBlock { Text = subtitle, FontSize = 11.5, Foreground = Theme.TextMuted, Margin = new Thickness(0, 2, 0, 0) });
        Grid.SetColumn(st, 1);
        g.Children.Add(st);

        if (right != null)
        {
            Grid.SetColumn(right, 2);
            g.Children.Add(right);
        }
        else if (chevron)
        {
            var ch = Glyph("E76C", 12, Theme.Chevron);
            Grid.SetColumn(ch, 2);
            g.Children.Add(ch);
        }

        b.Child = g;
        b.MouseEnter += (_, _) => b.Background = Theme.RowHover;
        b.MouseLeave += (_, _) => b.Background = Theme.Row;
        if (onClick != null)
        {
            b.MouseLeftButtonUp += (_, _) => onClick();
        }
        return b;
    }

    /// <summary>Ligne dépliable : un clic sur la ligne ouvre/ferme le panneau de contrôle.</summary>
    public static FrameworkElement Expandable(string icon, string title, string subtitle, UIElement content, bool openByDefault = false)
    {
        var host = new StackPanel { Margin = new Thickness(0, 0, 0, 0) };
        var panel = new Border
        {
            CornerRadius = new CornerRadius(12),
            Background = Theme.Row,
            BorderBrush = Theme.RowBorder,
            BorderThickness = new Thickness(1),
            Padding = new Thickness(16, 12, 16, 14),
            Margin = new Thickness(16, 0, 16, 12),
            Visibility = openByDefault ? Visibility.Visible : Visibility.Collapsed,
            Child = content,
        };
        var chevron = Glyph("E70D", 11, Theme.Chevron);
        chevron.RenderTransform = new RotateTransform(openByDefault ? 0 : -90);
        chevron.RenderTransformOrigin = new Point(0.5, 0.5);

        var row = Row(icon, title, subtitle, null, false, chevron);
        row.MouseLeftButtonUp += (_, _) =>
        {
            var open = panel.Visibility != Visibility.Visible;
            panel.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            chevron.RenderTransform = new RotateTransform(open ? 0 : -90);
        };
        host.Children.Add(row);
        host.Children.Add(panel);
        return host;
    }
}
