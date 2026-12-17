using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SetupWizard.Screens;

/// <summary>Vidéo 00:54 : tableau de sélection de partition (Nom/Taille/Espace libre/Type).
/// 100% factice : données d'exemple affichées à titre purement visuel, AUCUNE lecture du
/// disque réel, AUCUNE action de partitionnement — le vrai Setup qui suit présente le vrai
/// écran de partitionnement avec les vrais disques de la machine.</summary>
internal static class Partition
{
    public static UIElement Build(Action onNext)
    {
        var card = SetupChrome.Card();
        var stack = new StackPanel();

        stack.Children.Add(SetupChrome.Title("Où voulez-vous installer Windows 12 ?"));
        stack.Children.Add(SetupChrome.Body("Exemple d'affichage — le vrai Setup qui suit vous montrera vos disques réels."));

        var grid = new DataGrid
        {
            AutoGenerateColumns = false,
            IsReadOnly = true,
            HeadersVisibility = DataGridHeadersVisibility.Column,
            Background = Brushes.Transparent,
            RowBackground = new SolidColorBrush(Color.FromArgb(0x11, 0xFF, 0xFF, 0xFF)),
            Foreground = Brushes.White,
            BorderThickness = new Thickness(0),
            GridLinesVisibility = DataGridGridLinesVisibility.None,
            Height = 160,
            Margin = new Thickness(0, 0, 0, 20),
        };
        grid.Columns.Add(new DataGridTextColumn { Header = "Nom", Binding = new System.Windows.Data.Binding("Name"), Width = 160 });
        grid.Columns.Add(new DataGridTextColumn { Header = "Taille totale", Binding = new System.Windows.Data.Binding("Size"), Width = 120 });
        grid.Columns.Add(new DataGridTextColumn { Header = "Espace libre", Binding = new System.Windows.Data.Binding("Free"), Width = 120 });
        grid.Columns.Add(new DataGridTextColumn { Header = "Type", Binding = new System.Windows.Data.Binding("Type"), Width = 120 });
        grid.ItemsSource = new[]
        {
            new { Name = "Disque 0 Partition 1", Size = "512 Mo", Free = "0 Mo", Type = "Système", },
            new { Name = "Disque 0 Partition 2", Size = "237 Go", Free = "237 Go", Type = "Principale", },
        };
        stack.Children.Add(grid);

        var next = SetupChrome.PillButton("Suivant");
        next.Click += (_, _) => onNext();
        stack.Children.Add(next);

        card.Child = stack;
        return card;
    }
}
