using System;
using System.Windows;
using System.Windows.Controls;

namespace OobeWelcome.Screens;

/// <summary>Vidéo 05:33 : offre d'essai Microsoft 365. Cosmétique : ne déclenche aucun
/// vrai essai, aucune vraie transaction.</summary>
internal static class M365Trial
{
    public static UIElement Build(Action onNext)
    {
        var card = OobeChrome.Card(560);
        var stack = new StackPanel();

        stack.Children.Add(OobeChrome.Header("OFFRE"));
        stack.Children.Add(OobeChrome.Title("Essayez Microsoft 365 gratuitement"));
        stack.Children.Add(OobeChrome.Body(
            "Word, Excel, PowerPoint et 1 To de stockage OneDrive pendant 1 mois."));

        var skip = OobeChrome.PillButton("Non merci", primary: false);
        skip.Margin = new Thickness(0, 0, 12, 0);
        skip.Click += (_, _) => onNext();
        var accept = OobeChrome.PillButton("Essayer gratuitement");
        accept.Click += (_, _) => onNext();

        var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        row.Children.Add(skip);
        row.Children.Add(accept);
        stack.Children.Add(row);

        card.Child = stack;
        return card;
    }
}
