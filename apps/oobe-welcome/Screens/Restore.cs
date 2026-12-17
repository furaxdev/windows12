using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OobeWelcome.Screens;

/// <summary>Vidéo 04:54-05:09 : "Welcome back, Abdi!" — Restaurer depuis un ancien PC vs
/// Configurer comme nouvel appareil. Cosmétique : aucune vraie restauration OneDrive/compte
/// n'est effectuée, quel que soit le choix.</summary>
internal static class Restore
{
    public static UIElement Build(Action onNext)
    {
        var card = OobeChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(OobeChrome.Header("BON RETOUR"));
        stack.Children.Add(OobeChrome.Title("Restaurer vos applications et vos paramètres ?"));

        int selected = 0;
        var cards = new StackPanel();
        void Render()
        {
            cards.Children.Clear();
            string[] labels = { "Restaurer depuis DESKTOP-ANCIEN-PC", "Configurer comme nouvel appareil" };
            for (int i = 0; i < labels.Length; i++)
            {
                int idx = i;
                var label = new TextBlock { Text = labels[i], Foreground = Brushes.White, FontSize = 15 };
                var option = Card(label, idx == selected);
                option.MouseLeftButtonUp += (_, _) => { selected = idx; Render(); };
                cards.Children.Add(option);
            }
        }
        Render();
        stack.Children.Add(cards);

        var next = OobeChrome.PillButton("Suivant");
        next.Margin = new Thickness(0, 12, 0, 0);
        next.Click += (_, _) => onNext();
        stack.Children.Add(next);

        card.Child = stack;
        return card;
    }

    private static Border Card(UIElement content, bool selected) => new()
    {
        Child = content,
        Padding = new Thickness(20),
        Margin = new Thickness(0, 0, 0, 10),
        CornerRadius = new CornerRadius(12),
        Background = new SolidColorBrush(Color.FromArgb(selected ? (byte)0x22 : (byte)0x11, 0xFF, 0xFF, 0xFF)),
        BorderBrush = selected
            ? new LinearGradientBrush(Color.FromRgb(0xF4, 0x72, 0xB6), Color.FromRgb(0x3B, 0x4E, 0xE0), 0)
            : new SolidColorBrush(Color.FromArgb(0x33, 0xFF, 0xFF, 0xFF)),
        BorderThickness = new Thickness(selected ? 2 : 1),
        Cursor = System.Windows.Input.Cursors.Hand,
    };
}
