using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace OobeWelcome.Screens;

/// <summary>Vidéo 05:24 : "Let's customize your experience" — cases Gaming/École/Famille/
/// Divertissement/Créativité/Business. Cosmétique : les choix ne configurent rien de réel
/// côté système (pas d'app réellement installée/désinstallée en fonction des cases).</summary>
internal static class CustomizeExperience
{
    private static readonly string[] Options =
    {
        "🎮 Jeux", "🎓 École", "👨‍👩‍👧 Famille", "🎬 Divertissement", "🎨 Créativité", "💼 Business",
    };

    public static UIElement Build(Action onNext)
    {
        var card = OobeChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(OobeChrome.Header("PERSONNALISATION"));
        stack.Children.Add(OobeChrome.Title("Personnalisons votre expérience"));
        stack.Children.Add(OobeChrome.Body("Sélectionnez ce qui vous intéresse (facultatif)."));

        var grid = new UniformGrid { Columns = 2, Margin = new Thickness(0, 0, 0, 24) };
        foreach (var opt in Options)
        {
            grid.Children.Add(new CheckBox
            {
                Content = opt,
                Foreground = System.Windows.Media.Brushes.White,
                FontSize = 14,
                Margin = new Thickness(0, 0, 10, 14),
            });
        }
        stack.Children.Add(grid);

        var next = OobeChrome.PillButton("Suivant");
        next.Click += (_, _) => onNext();
        stack.Children.Add(next);

        card.Child = stack;
        return card;
    }
}
