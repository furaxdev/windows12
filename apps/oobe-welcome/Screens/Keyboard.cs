using System;
using System.Windows;
using System.Windows.Controls;

namespace OobeWelcome.Screens;

/// <summary>Vidéo 03:42 : disposition clavier secondaire (optionnelle). Cosmétique :
/// le clavier réel a déjà été fixé par autounattend.xml avant cette app.</summary>
internal static class Keyboard
{
    public static UIElement Build(Action onNext)
    {
        var card = OobeChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(OobeChrome.Header("CLAVIER"));
        stack.Children.Add(OobeChrome.Title("Voulez-vous ajouter une deuxième disposition de clavier ?"));
        stack.Children.Add(OobeChrome.Body("Vous pourrez toujours en ajouter d'autres plus tard."));

        var combo = new ComboBox
        {
            Width = 320,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 0, 0, 24),
        };
        combo.Items.Add("Aucune disposition supplémentaire");
        combo.Items.Add("Français (Suisse)");
        combo.Items.Add("QWERTY US");
        combo.SelectedIndex = 0;
        stack.Children.Add(combo);

        var skip = OobeChrome.PillButton("Ignorer", primary: false);
        skip.Margin = new Thickness(0, 0, 12, 0);
        skip.Click += (_, _) => onNext();
        var next = OobeChrome.PillButton("Suivant");
        next.Click += (_, _) => onNext();

        var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        row.Children.Add(skip);
        row.Children.Add(next);
        stack.Children.Add(row);

        card.Child = stack;
        return card;
    }
}
