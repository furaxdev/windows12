using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace FuraxSettings;

/// <summary>
/// Fenêtre « Settings » reconstruite au pixel près d'après la vidéo concept :
/// coordonnées, tailles, couleurs et icônes relevées sur les frames 444 s (sombre) et
/// 456 s (clair) en 1920×1080 — la fenêtre y mesure 1188×776 px (c'est la taille de l'app).
/// Tout est posé en absolu dans un Canvas, avec les crops d'icônes de la vidéo.
/// </summary>
internal static class Chrome
{
    public const double W = 1188;
    public const double H = 776;

    /// <summary>Catégories de la sidebar dans l'ordre de la vidéo (11), avec leur crop d'icône.</summary>
    public static readonly (string Key, string Label, string Asset)[] NavItems =
    {
        ("system", "System", "nav_system.png"),
        ("bluetooth", "Bluetooth & devices", "nav_bluetooth.png"),
        ("network", "Network & Internet", "nav_network.png"),
        ("personalization", "Personalization", "nav_personalization.png"),
        ("apps", "Apps", "nav_apps.png"),
        ("accounts", "Accounts", "nav_accounts.png"),
        ("time", "Time & language", "nav_time.png"),
        ("gaming", "Gaming", "nav_gaming.png"),
        ("accessibility", "Accessibility", "nav_accessibility.png"),
        ("privacy", "Privacy & security", "nav_privacy.png"),
        ("update", "Windows Update", "nav_update.png"),
    };

    /// <summary>Ordonnée (centre) de l'icône de nav k — mesuré : 393,5 px et pas de 44,5 px dans la vidéo.</summary>
    public static double NavCenter(int k) => 271.5 + 44.5 * k;

    public static TextBlock Text(string s, double x, double y, double size, Brush brush, FontWeight? weight = null)
    {
        var t = new TextBlock
        {
            Text = s,
            FontSize = size,
            Foreground = brush,
            FontWeight = weight ?? FontWeights.Normal,
            FontFamily = new FontFamily("Segoe UI Variable Text, Segoe UI"),
        };
        TextOptions.SetTextFormattingMode(t, TextFormattingMode.Ideal);
        Canvas.SetLeft(t, x);
        Canvas.SetTop(t, y);
        return t;
    }

    // ------------------------------------------------------------------ barre de titre

    public static void TopBar(Canvas c, Window w)
    {
        // zone de drag (derrière le reste : ajoutée en premier)
        var drag = new Border { Width = W, Height = 90, Background = Brushes.Transparent };
        drag.MouseLeftButtonDown += (_, e) =>
        {
            if (e.ClickCount == 2) { Program.ToggleMax(w); return; }
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                try { w.DragMove(); } catch { /* déjà relâché */ }
            }
        };
        c.Children.Add(drag);

        var p = Theme.Dark ? "d" : "";
        c.Children.Add(Assets.Img(p + "burger.png", 25, 32));
        c.Children.Add(Assets.Img(p + "gear.png", 76, 34));
        c.Children.Add(Text("Settings", 122, 33, 19, Theme.Text));

        var tab = new Border
        {
            Width = 254,
            Height = 48,
            CornerRadius = new CornerRadius(10),
            Background = Theme.TabGradient(),
        };
        Canvas.SetLeft(tab, 301);
        Canvas.SetTop(tab, 23);
        c.Children.Add(tab);

        c.Children.Add(Assets.Img("tab_gear.png", 312, 30));
        c.Children.Add(Text("Settings", 342, 36, 17, Brushes.White));
        c.Children.Add(Assets.Img("tab_plus.png", 507, 28));

        var tabClose = Assets.Img(Theme.Dark ? "dtab_close.png" : "tab_close.png", 571, 34);
        tabClose.Cursor = Cursors.Hand;
        tabClose.MouseLeftButtonUp += (_, _) => w.Close();
        c.Children.Add(tabClose);

        c.Children.Add(Assets.Img(p + "win_min.png", 1049, 32));
        var max = Assets.Img(p + "win_max.png", 1093, 32);
        max.Cursor = Cursors.Hand;
        max.MouseLeftButtonUp += (_, _) => Program.ToggleMax(w);
        c.Children.Add(max);
        var close = Assets.Img(p + "win_close.png", 1135, 32);
        close.Cursor = Cursors.Hand;
        close.MouseLeftButtonUp += (_, _) => w.Close();
        c.Children.Add(close);
    }

    // ------------------------------------------------------------------ barre latérale

    public static void Sidebar(Canvas c)
    {
        c.Children.Add(Assets.Img("avatar.png", 23, 106));
        c.Children.Add(Text(Environment.UserName, 111, 99, 30, Theme.Text, FontWeights.SemiBold));
        c.Children.Add(Text("Local account", 111, 142, 16, Theme.TextMuted));

        // recherche (boîte blanche 271×39, rayon 10)
        var box = new Border
        {
            Width = 271,
            Height = 39,
            CornerRadius = new CornerRadius(10),
            Background = Theme.SearchBg,
        };
        Canvas.SetLeft(box, 16);
        Canvas.SetTop(box, 189);
        c.Children.Add(box);
        c.Children.Add(Assets.Img(Theme.Dark ? "dsearch.png" : "search.png", 24, 195));
        c.Children.Add(Text("Search anything", 62, 197, 18, Theme.TextMuted));

        for (var k = 0; k < NavItems.Length; k++)
        {
            var (key, label, asset) = NavItems[k];
            var cy = NavCenter(k);

            if (Program.CurrentPage == key)
            {
                var hl = new Border
                {
                    Width = 271,
                    Height = 36,
                    CornerRadius = new CornerRadius(10),
                    Background = Theme.NavSelected,
                };
                Canvas.SetLeft(hl, 16);
                Canvas.SetTop(hl, cy - 18);
                c.Children.Add(hl);
            }

            var icon = Assets.Img((Theme.Dark ? "nd_" : "nav_") + asset.Substring(4), 38, cy - 14);
            icon.Cursor = Cursors.Hand;
            icon.MouseLeftButtonUp += (_, _) => Program.Navigate(key);
            c.Children.Add(icon);

            var lbl = Text(label, 78, cy - 13, 19, Theme.Text);
            lbl.Cursor = Cursors.Hand;
            lbl.MouseLeftButtonUp += (_, _) => Program.Navigate(key);
            c.Children.Add(lbl);
        }
    }

    // ------------------------------------------------------------------ contenu

    public static void Title(Canvas c, string text) => c.Children.Add(Text(text, 336, 103, 40, Theme.Text, FontWeights.SemiBold));

    /// <summary>Ligne de réglage : carte 824×88 à x=333, icône crop 30×28, titre, sous-titre, chevron.</summary>
    public static Border Row(Canvas c, double top, string iconAsset, string title, string subtitle, Action? onClick = null, UIElement? right = null)
    {
        var rect = new Border
        {
            Width = 824,
            Height = 88,
            CornerRadius = new CornerRadius(16),
            Background = Theme.Card,
            BorderBrush = Theme.CardBorder,
            BorderThickness = new Thickness(1),
            Cursor = onClick != null ? Cursors.Hand : Cursors.Arrow,
        };
        Canvas.SetLeft(rect, 333);
        Canvas.SetTop(rect, top);
        c.Children.Add(rect);

        c.Children.Add(Assets.Img(iconAsset, 364, top + 30));
        c.Children.Add(Text(title, 414, top + 17, 26, Theme.Text, FontWeights.SemiBold));
        c.Children.Add(Text(subtitle, 414, top + 51, 15, Theme.TextMuted));

        if (right != null)
        {
            Canvas.SetRight(right, 24);
            Canvas.SetTop(right, top + 28);
            c.Children.Add(right);
        }
        else
        {
            c.Children.Add(Assets.Img(Theme.Dark ? "dchevron.png" : "chevron.png", 1113, top + 29));
        }

        rect.MouseEnter += (_, _) => rect.Background = Theme.CardHover;
        rect.MouseLeave += (_, _) => rect.Background = Theme.Card;
        if (onClick != null)
        {
            rect.MouseLeftButtonUp += (_, _) => onClick();
        }
        return rect;
    }
}
