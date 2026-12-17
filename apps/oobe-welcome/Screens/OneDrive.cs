using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OobeWelcome.Screens;

/// <summary>Vidéo 05:30 : choix OneDrive (stockage cloud vs local). Cosmétique : ne
/// configure aucun vrai client OneDrive ni dossier de synchronisation.</summary>
internal static class OneDrive
{
    public static UIElement Build(Action onNext)
    {
        var card = OobeChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(OobeChrome.Header("SAUVEGARDE"));
        stack.Children.Add(OobeChrome.Title("Sauvegardez vos fichiers avec OneDrive"));
        stack.Children.Add(OobeChrome.Body(
            "Vos documents, images et bureau peuvent être sauvegardés et synchronisés dans le cloud."));

        var toggleRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 24) };
        var cloud = new CheckBox { Content = "Sauvegarder dans OneDrive", Foreground = Brushes.White, IsChecked = true };
        toggleRow.Children.Add(cloud);
        stack.Children.Add(toggleRow);

        var next = OobeChrome.PillButton("Suivant");
        next.Click += (_, _) => onNext();
        stack.Children.Add(next);

        card.Child = stack;
        return card;
    }
}
