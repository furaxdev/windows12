using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SetupWizard.Screens;

/// <summary>Vidéo 00:39 : "Choose your edition", liste de 6 éditions (n'apparaît en
/// réalité que sur une ISO multi-édition). Cosmétique : le choix n'est pas transmis au
/// vrai Setup, qui proposera sa propre sélection d'édition si l'ISO en contient plusieurs.</summary>
internal static class Edition
{
    private static readonly string[] Editions =
    {
        "Windows 12 Pro",
        "Windows 12 Home",
        "Windows 12 Enterprise",
        "Windows 12 Education",
        "Windows 12 Pro Education",
        "Windows 12 SE",
    };

    public static UIElement Build(Action onNext)
    {
        var card = SetupChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(SetupChrome.Title("Choisissez votre édition"));
        stack.Children.Add(SetupChrome.Body("Sélectionnez l'édition à installer."));

        int selected = 0;
        var cardsPanel = new StackPanel();
        void Render()
        {
            cardsPanel.Children.Clear();
            for (int i = 0; i < Editions.Length; i++)
            {
                int idx = i;
                var label = new TextBlock { Text = Editions[i], Foreground = Brushes.White, FontSize = 15 };
                var option = SetupChrome.SelectableCard(label, idx == selected);
                option.MouseLeftButtonUp += (_, _) => { selected = idx; Render(); };
                cardsPanel.Children.Add(option);
            }
        }
        Render();
        stack.Children.Add(cardsPanel);

        var next = SetupChrome.PillButton("Suivant");
        next.Margin = new Thickness(0, 12, 0, 0);
        next.Click += (_, _) => onNext();
        stack.Children.Add(next);

        card.Child = stack;
        return card;
    }
}
