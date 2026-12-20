using System;
using System.IO;
using System.Linq;
using System.Management;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Windows12HealthReport;

/// <summary>Rapport de santé système au démarrage (backlog docs/FEATURES.md #83 :
/// "Rapport de santé système (espace disque, RAM, température) au démarrage"). Lit les
/// VRAIES valeurs de la machine (DriveInfo, WMI Win32_OperatingSystem/Win32_Processor,
/// WMI root\WMI MSAcpi_ThermalZoneTemperature pour la température) — aucune valeur
/// inventée. La température n'est PAS disponible sur tout le matériel (dépend du
/// firmware/pilotes ACPI) : si WMI échoue ou ne renvoie rien, affiche explicitement
/// "non disponible sur ce matériel" plutôt qu'une fausse valeur.</summary>
public static class Program
{
    [STAThread]
    public static void Main()
    {
        var app = new Application();
        var window = BuildWindow();
        app.Run(window);
    }

    private static Window BuildWindow()
    {
        var root = new Grid { Background = new SolidColorBrush(Color.FromRgb(0x14, 0x10, 0x1F)) };
        var scroll = new ScrollViewer { Margin = new Thickness(24) };
        var stack = new StackPanel();
        scroll.Content = stack;
        root.Children.Add(scroll);

        stack.Children.Add(Title("Rapport de santé système"));

        stack.Children.Add(SectionTitle("Disques"));
        try
        {
            foreach (var drive in DriveInfo.GetDrives().Where(d => d.IsReady))
            {
                double totalGb = drive.TotalSize / 1024.0 / 1024 / 1024;
                double freeGb = drive.TotalFreeSpace / 1024.0 / 1024 / 1024;
                stack.Children.Add(Line($"{drive.Name} : {freeGb:F1} Go libres / {totalGb:F1} Go"));
            }
        }
        catch (Exception ex)
        {
            stack.Children.Add(Line($"Disques : erreur de lecture ({ex.Message})"));
        }

        stack.Children.Add(SectionTitle("Mémoire (RAM)"));
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize, FreePhysicalMemory FROM Win32_OperatingSystem");
            foreach (ManagementObject mo in searcher.Get())
            {
                double totalMb = Convert.ToDouble(mo["TotalVisibleMemorySize"]) / 1024.0;
                double freeMb = Convert.ToDouble(mo["FreePhysicalMemory"]) / 1024.0;
                stack.Children.Add(Line($"{freeMb:F0} Mo libres / {totalMb:F0} Mo"));
            }
        }
        catch (Exception ex)
        {
            stack.Children.Add(Line($"RAM : non disponible ({ex.Message})"));
        }

        stack.Children.Add(SectionTitle("Processeur"));
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT Name, NumberOfCores, NumberOfLogicalProcessors FROM Win32_Processor");
            foreach (ManagementObject mo in searcher.Get())
            {
                stack.Children.Add(Line($"{mo["Name"]} — {mo["NumberOfCores"]} cœurs / {mo["NumberOfLogicalProcessors"]} threads"));
            }
        }
        catch (Exception ex)
        {
            stack.Children.Add(Line($"Processeur : non disponible ({ex.Message})"));
        }

        stack.Children.Add(SectionTitle("Température"));
        try
        {
            using var searcher = new ManagementObjectSearcher(@"root\WMI", "SELECT CurrentTemperature FROM MSAcpi_ThermalZoneTemperature");
            var results = searcher.Get().Cast<ManagementObject>().ToList();
            if (results.Count == 0)
            {
                stack.Children.Add(Line("Non disponible sur ce matériel (aucune zone thermique ACPI exposée)."));
            }
            else
            {
                foreach (var mo in results)
                {
                    double tenthsKelvin = Convert.ToDouble(mo["CurrentTemperature"]);
                    double celsius = (tenthsKelvin / 10.0) - 273.15;
                    stack.Children.Add(Line($"{celsius:F1} °C"));
                }
            }
        }
        catch
        {
            stack.Children.Add(Line("Non disponible sur ce matériel (ACPI thermal zone inaccessible)."));
        }

        var closeButton = new Button
        {
            Content = "Fermer",
            Margin = new Thickness(0, 24, 0, 0),
            Padding = new Thickness(20, 8, 20, 8),
            HorizontalAlignment = HorizontalAlignment.Right,
        };
        closeButton.Click += (_, _) => Application.Current.Shutdown();
        stack.Children.Add(closeButton);

        return new Window
        {
            Content = root,
            Width = 520,
            Height = 560,
            Title = "Windows 12 - Santé système",
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
        };
    }

    private static TextBlock Title(string text) => new()
    {
        Text = text, FontSize = 24, FontWeight = FontWeights.SemiBold,
        Foreground = Brushes.White, Margin = new Thickness(0, 0, 0, 20),
    };

    private static TextBlock SectionTitle(string text) => new()
    {
        Text = text, FontSize = 15, FontWeight = FontWeights.SemiBold,
        Foreground = new SolidColorBrush(Color.FromRgb(0xA7, 0x8B, 0xFA)),
        Margin = new Thickness(0, 16, 0, 6),
    };

    private static TextBlock Line(string text) => new()
    {
        Text = text, FontSize = 13, Foreground = Brushes.White,
        TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 4),
    };
}
