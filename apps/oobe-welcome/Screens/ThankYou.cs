using System.Windows;
using System.Windows.Controls;

namespace OobeWelcome.Screens;

/// <summary>Écran final "Thank you!" — voir docs/VIDEO_ANALYSIS.md ("05:36 — écran Thank
/// you! de fin d'OOBE"). Ferme l'app au clic ; l'utilisateur se retrouve directement sur le
/// bureau, les réglages de l'écran Personalize ayant déjà été appliqués en live.</summary>
internal static class ThankYou
{
    public static UIElement Build(System.Action onFinish)
    {
        var card = OobeChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(OobeChrome.Header("WINDOWS 12 BETA"));
        stack.Children.Add(OobeChrome.Title("Merci !"));
        stack.Children.Add(OobeChrome.Body(
            "Tout est prêt. Un raccourci de désinstallation des personnalisations " +
            "n'existe plus dans ce build — la restauration système native de Windows " +
            "reste disponible si besoin."));

        var finishButton = OobeChrome.PillButton("Terminer");
        finishButton.Click += (_, _) => onFinish();
        stack.Children.Add(finishButton);

        card.Child = stack;
        return card;
    }
}
