using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SetupWizard.Screens;

/// <summary>Vidéo 00:45 : "Upgrade" (désactivé) vs "Custom", cartes sélectionnables.</summary>
internal static class InstallType
{
    public static UIElement Build(Action onNext)
    {
        var card = SetupChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(SetupChrome.Title("Quel type d'installation voulez-vous ?"));

        var upgradeContent = new StackPanel();
        upgradeContent.Children.Add(new TextBlock { Text = "Mettre à niveau", Foreground = Brushes.White, FontSize = 16, FontWeight = FontWeights.SemiBold });
        upgradeContent.Children.Add(new TextBlock
        {
            Text = "Démarrez l'installation depuis Windows pour mettre à niveau.",
            Foreground = new SolidColorBrush(Color.FromArgb(0x99, 0xFF, 0xFF, 0xFF)),
            FontSize = 12,
            TextWrapping = TextWrapping.Wrap,
        });
        var upgrade = SetupChrome.SelectableCard(upgradeContent, false);
        upgrade.Opacity = 0.5;
        upgrade.IsHitTestVisible = false;
        stack.Children.Add(upgrade);

        var customContent = new StackPanel();
        customContent.Children.Add(new TextBlock { Text = "Personnalisée", Foreground = Brushes.White, FontSize = 16, FontWeight = FontWeights.SemiBold });
        customContent.Children.Add(new TextBlock
        {
            Text = "Installez une copie neuve de Windows 12 (recommandé).",
            Foreground = new SolidColorBrush(Color.FromArgb(0x99, 0xFF, 0xFF, 0xFF)),
            FontSize = 12,
            TextWrapping = TextWrapping.Wrap,
        });
        var custom = SetupChrome.SelectableCard(customContent, true);
        stack.Children.Add(custom);

        var next = SetupChrome.PillButton("Suivant");
        next.Margin = new Thickness(0, 16, 0, 0);
        next.Click += (_, _) => onNext();
        stack.Children.Add(next);

        card.Child = stack;
        return card;
    }
}
