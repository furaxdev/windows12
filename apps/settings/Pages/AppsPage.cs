using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using FuraxSettings.Native;

namespace FuraxSettings.Pages;

/// <summary>Page "Applications Furax" — active/désactive le démarrage automatique des
/// apps déjà déposées par le builder (Cortana, Taskbar), si leurs modules expérimentaux
/// étaient activés au build. Ne dépose ni ne compile rien elle-même : juste la clé Run.</summary>
internal static class AppsPage
{
    public static UIElement Build()
    {
        var stack = new StackPanel();
        stack.Children.Add(SettingsChrome.SectionTitle("Applications Furax"));

        stack.Children.Add(BuildToggleCard(
            "Furax Cortana",
            "Assistant local (100% offline), actions soumises à confirmation.",
            "Windows12Cortana",
            @"C:\Windows12\cortana\Cortana.exe"));

        stack.Children.Add(BuildToggleCard(
            "Barre des tâches flottante",
            "Remplace visuellement la barre des tâches par 3 pilules flottantes.",
            "Windows12Taskbar",
            @"C:\Windows12\taskbar\Taskbar.exe"));

        return new ScrollViewer { Content = stack, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    }

    private static Border BuildToggleCard(string title, string description, string runValueName, string exePath)
    {
        var card = SettingsChrome.Card(width: 760);
        var row = new Grid();
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var textStack = new StackPanel();
        textStack.Children.Add(new TextBlock
        {
            Text = title,
            FontSize = 17,
            FontWeight = FontWeights.SemiBold,
            Foreground = Brushes.White,
            Margin = new Thickness(0, 0, 0, 4),
        });
        textStack.Children.Add(new TextBlock
        {
            Text = description,
            FontSize = 13,
            Foreground = new SolidColorBrush(Color.FromArgb(0xCC, 0xFF, 0xFF, 0xFF)),
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 560,
        });
        Grid.SetColumn(textStack, 0);
        row.Children.Add(textStack);

        var toggle = new CheckBox
        {
            VerticalAlignment = VerticalAlignment.Center,
            IsChecked = NativeMethods.IsAppAutostartEnabled(runValueName),
        };
        toggle.Checked += (_, _) => NativeMethods.SetAppAutostart(runValueName, exePath, true);
        toggle.Unchecked += (_, _) => NativeMethods.SetAppAutostart(runValueName, exePath, false);
        Grid.SetColumn(toggle, 1);
        row.Children.Add(toggle);

        card.Child = row;
        return card;
    }
}
