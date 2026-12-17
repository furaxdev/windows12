using System;
using System.Windows;
using System.Windows.Controls;

namespace SetupWizard.Screens;

/// <summary>Vidéo 01:17 : écran "Restart". Ici, "Redémarrer" ferme simplement notre app —
/// winpeshl.ini enchaîne alors sur le vrai X:\sources\setup.exe (aucun vrai redémarrage
/// machine n'est déclenché par cette app).</summary>
internal static class Restart
{
    public static UIElement Build(Action onNext)
    {
        var card = SetupChrome.Card(520);
        var stack = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };

        stack.Children.Add(SetupChrome.Title("Prêt à continuer"));
        stack.Children.Add(SetupChrome.Body("Windows va maintenant lancer l'installation complète."));

        var next = SetupChrome.PillButton("Continuer");
        next.HorizontalAlignment = HorizontalAlignment.Center;
        next.Click += (_, _) => onNext();
        stack.Children.Add(next);

        card.Child = stack;
        return card;
    }
}
