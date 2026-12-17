using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SetupWizard.Screens;

/// <summary>Vidéo 00:21 : "Activate Windows", indicateur d'étapes "1 Collecting
/// information / 2 Installing Windows" + champ clé produit. Cosmétique : la clé saisie
/// n'est ni validée ni transmise, le vrai Setup qui suit gère l'activation réelle.</summary>
internal static class Activate
{
    public static UIElement Build(Action onNext)
    {
        var card = SetupChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(SetupChrome.Title("Activer Windows"));
        stack.Children.Add(SetupChrome.Body("Saisissez votre clé de produit, ou passez cette étape pour l'activer plus tard."));

        var keyBox = new TextBox
        {
            FontSize = 18,
            Padding = new Thickness(10),
            Margin = new Thickness(0, 0, 0, 12),
            MaxLength = 29,
            Background = new SolidColorBrush(Color.FromArgb(0x22, 0xFF, 0xFF, 0xFF)),
            Foreground = Brushes.White,
            BorderBrush = new SolidColorBrush(Color.FromArgb(0x55, 0xFF, 0xFF, 0xFF)),
            Text = "XXXXX-XXXXX-XXXXX-XXXXX-XXXXX",
        };
        stack.Children.Add(keyBox);

        var skip = new TextBlock
        {
            Text = "Je n'ai pas de clé de produit",
            Foreground = new SolidColorBrush(Color.FromArgb(0xBB, 0xFF, 0xFF, 0xFF)),
            TextDecorations = TextDecorations.Underline,
            Cursor = System.Windows.Input.Cursors.Hand,
            Margin = new Thickness(0, 0, 0, 24),
        };
        stack.Children.Add(skip);

        stack.Children.Add(SetupChrome.StepIndicator(new[] { "Collecte des informations", "Installation de Windows" }, 0));

        var next = SetupChrome.PillButton("Suivant");
        next.Margin = new Thickness(0, 24, 0, 0);
        next.Click += (_, _) => onNext();
        skip.MouseLeftButtonUp += (_, _) => onNext();
        stack.Children.Add(next);

        card.Child = stack;
        return card;
    }
}
