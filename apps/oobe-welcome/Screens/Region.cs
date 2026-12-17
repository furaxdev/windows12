using System;
using System.Windows;
using System.Windows.Controls;

namespace OobeWelcome.Screens;

/// <summary>Vidéo 03:33 : "Is this the right country or region?" — recherche + liste.
/// Cosmétique : la vraie région système a déjà été fixée par autounattend.xml
/// (fr-FR) avant même que cette app ne démarre.</summary>
internal static class Region
{
    private static readonly string[] Regions =
    {
        "France", "Belgique", "Suisse", "Canada", "Luxembourg", "Monaco",
    };

    public static UIElement Build(Action onNext)
    {
        var card = OobeChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(OobeChrome.Header("RÉGION"));
        stack.Children.Add(OobeChrome.Title("Est-ce le bon pays ou la bonne région ?"));
        stack.Children.Add(OobeChrome.Body("Nous nous en servirons pour vous proposer le bon contenu local."));

        var list = new ListBox
        {
            ItemsSource = Regions,
            SelectedIndex = 0,
            Height = 180,
            Background = System.Windows.Media.Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Margin = new Thickness(0, 0, 0, 24),
        };
        stack.Children.Add(list);

        var next = OobeChrome.PillButton("Suivant");
        next.Click += (_, _) => onNext();
        stack.Children.Add(next);

        card.Child = stack;
        return card;
    }
}
