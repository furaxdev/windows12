using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OobeWelcome.Screens;

/// <summary>Vidéo 03:27 : "Let's name your device". Cosmétique : la saisie n'est pas
/// réellement appliquée comme nom d'ordinateur (changer le nom machine réel exige un
/// redémarrage et touche des API système hors scope de cette app).</summary>
internal static class DeviceName
{
    public static UIElement Build(Action onNext)
    {
        var card = OobeChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(OobeChrome.Header("NOMMER VOTRE APPAREIL"));
        stack.Children.Add(OobeChrome.Title("Nommez votre appareil"));
        stack.Children.Add(OobeChrome.Body(
            "Vous pourrez le changer plus tard dans Paramètres > Système > À propos."));

        var box = OobeChrome.TextField();
        box.Text = "DESKTOP-WIN12";
        stack.Children.Add(box);

        stack.Children.Add(new TextBlock
        {
            Text = "Le nom doit comporter entre 1 et 15 caractères et ne peut pas contenir d'espace.",
            FontSize = 12,
            Foreground = new SolidColorBrush(Color.FromArgb(0x99, 0xFF, 0xFF, 0xFF)),
            Margin = new Thickness(0, -8, 0, 24),
            TextWrapping = TextWrapping.Wrap,
        });

        var next = OobeChrome.PillButton("Suivant");
        next.Click += (_, _) => onNext();
        stack.Children.Add(next);

        card.Child = stack;
        return card;
    }
}
