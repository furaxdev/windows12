using System.Windows;
using System.Windows.Controls;

namespace OobeWelcome.Screens;

/// <summary>Premier écran : "Set Up Windows 12" — même gabarit de carte que la vidéo concept
/// (header persistant + titre + corps + bouton d'action en bas à droite), voir
/// docs/VIDEO_ANALYSIS.md ("03:18 — carte de wizard Set Up Windows").</summary>
internal static class Welcome
{
    public static UIElement Build(System.Action onNext)
    {
        var card = OobeChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(OobeChrome.Header("WINDOWS 12 BETA"));
        stack.Children.Add(OobeChrome.Title("Bienvenue !"));
        stack.Children.Add(OobeChrome.Body(
            "Ton PC est installé sur une base Windows 11 officielle, personnalisée par " +
            "FuraxDev. Quelques réglages rapides avant de commencer."));

        var nextButton = OobeChrome.PillButton("Suivant");
        nextButton.Click += (_, _) => onNext();
        stack.Children.Add(nextButton);

        card.Child = stack;
        return card;
    }
}
