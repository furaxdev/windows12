using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Microsoft.Win32;

namespace FuraxSettings.Pages;

/// <summary>
/// Page « System » — reprise de la frame 444 s de la vidéo : carte appareil (aperçu, nom du
/// PC, processeur, RAM) + à droite Microsoft 365, OneDrive et Automatic Updates, puis les
/// lignes Display / Sound / Notifications / Focus assist / Power &amp; battery.
/// </summary>
internal static class SystemPage
{
    public static UIElement Build()
    {
        var stack = new StackPanel { MaxWidth = 780 };
        stack.Children.Add(Chrome.PageTitle("System"));
        stack.Children.Add(Hero());

        stack.Children.Add(Chrome.Row("E7F4", "Display", "Monitors, brightness, night light, display profile"));
        stack.Children.Add(Chrome.Row("E767", "Sound", "Volume levels, output, input, sound devices"));
        stack.Children.Add(Chrome.Row("EA8F", "Notifications", "Alerts from apps and system"));
        stack.Children.Add(Chrome.Row("E708", "Focus assist", "Notifications, automatic rules"));
        stack.Children.Add(Chrome.Row("E7E8", "Power & battery", "Sleep, battery usage, battery saver"));

        return stack;
    }

    private static FrameworkElement Hero()
    {
        var card = Chrome.Card(padding: 16, marginBottom: 14);
        var root = new Grid();
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(330) });

        // ---- gauche : aperçu + identité de la machine ----
        var left = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        var thumb = new Border
        {
            Width = 120,
            Height = 80,
            CornerRadius = new CornerRadius(8),
            BorderBrush = Theme.Glyph,
            BorderThickness = new Thickness(2),
            Background = WallpaperAssets.Thumb(Program.CurrentWallpaper),
        };
        left.Children.Add(thumb);

        var info = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(14, 0, 0, 0) };
        info.Children.Add(new TextBlock { Text = Environment.MachineName, FontSize = 16, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text });
        info.Children.Add(new TextBlock { Text = CpuName(), FontSize = 12, Foreground = Theme.TextMuted, Margin = new Thickness(0, 5, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 230 });
        info.Children.Add(new TextBlock { Text = $"{RamGb():0.0} GB RAM", FontSize = 12, Foreground = Theme.TextMuted, Margin = new Thickness(0, 2, 0, 0) });
        left.Children.Add(info);
        root.Children.Add(left);

        // ---- droite : Microsoft 365 · OneDrive · Automatic Updates ----
        var right = new Grid { Margin = new Thickness(10, 0, 0, 0) };
        right.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        right.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var m365 = InfoBlock(M365Icon(), "Microsoft 365", "View benefits");
        Grid.SetColumn(m365, 0);
        right.Children.Add(m365);

        var oneDrive = InfoBlock(Span("E753", 20, Theme.Hex("#2B7CD3")), "OneDrive", "Manage");
        Grid.SetColumn(oneDrive, 1);
        right.Children.Add(oneDrive);

        var updates = InfoBlock(Span("E895", 19, Theme.Hex("#3AA0FF")), "Automatic Updates", "Last checked: 12 hours ago");
        updates.Margin = new Thickness(0, 12, 0, 0);
        Grid.SetColumn(updates, 0);
        Grid.SetColumnSpan(updates, 2);
        Grid.SetRow(updates, 1);
        right.Children.Add(updates);

        root.Children.Add(right);
        card.Child = root;
        return card;
    }

    private static FrameworkElement InfoBlock(UIElement icon, string title, string subtitle)
    {
        var g = new Grid { Margin = new Thickness(0, 2, 0, 0) };
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var ic = new ContentControl
        {
            Content = icon,
            Width = 26,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 2, 8, 0),
            IsTabStop = false,
        };
        g.Children.Add(ic);

        var st = new StackPanel();
        st.Children.Add(new TextBlock { Text = title, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text });
        st.Children.Add(new TextBlock { Text = subtitle, FontSize = 10.5, Foreground = Theme.TextMuted, Margin = new Thickness(0, 1, 0, 0) });
        Grid.SetColumn(st, 1);
        g.Children.Add(st);
        return g;
    }

    /// <summary>Icône « 4 carrés » de Microsoft 365 (rouge/vert/bleu/jaune), comme dans la vidéo.</summary>
    private static UIElement M365Icon()
    {
        var grid = new UniformGrid { Rows = 2, Columns = 2, Width = 18, Height = 18 };
        foreach (var hex in new[] { "#F25022", "#7FBA00", "#00A4EF", "#FFB900" })
        {
            grid.Children.Add(new Border
            {
                Margin = new Thickness(1),
                CornerRadius = new CornerRadius(1.5),
                Background = Theme.Solid(hex),
            });
        }
        return grid;
    }

    private static TextBlock Span(string glyph, double size, Color color) => new()
    {
        Text = char.ConvertFromUtf32(Convert.ToInt32(glyph, 16)),
        FontFamily = new FontFamily("Segoe MDL2 Assets"),
        FontSize = size,
        Foreground = new SolidColorBrush(color),
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
    };

    private static string CpuName()
    {
        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
            if (key?.GetValue("ProcessorNameString") is string name && name.Trim().Length > 0)
            {
                return name.Trim();
            }
        }
        catch
        {
            // pas grave : on retombe sur le nombre de cœurs
        }
        return $"{Environment.ProcessorCount} logical processors";
    }

    private static double RamGb()
    {
        try
        {
            return GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1024.0 / 1024.0 / 1024.0;
        }
        catch
        {
            return 0;
        }
    }
}
