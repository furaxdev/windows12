using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace Windows12LocalShare;

/// <summary>Partage de fichiers local façon "AirDrop" (backlog docs/FEATURES.md #57).
///
/// ⚠️ Conception sécurité (pas une app jetée vite fait) : AUCUN octet de fichier n'est
/// jamais écrit sur le disque sans un clic explicite "Accepter" de l'utilisateur. Le
/// protocole lit d'abord un petit en-tête (nom de l'expéditeur, nom de fichier, taille),
/// AFFICHE une boîte de dialogue de confirmation, et ne lit la suite du flux réseau
/// (les données réelles du fichier) qu'après acceptation explicite — jamais avant,
/// jamais en silence. Sans ce consentement, n'importe quelle machine du même réseau
/// Wi-Fi aurait pu écrire des fichiers arbitraires sur ce PC : c'est exactement le
/// risque identifié avant de commencer ce module, et la raison de cette conception.
///
/// Découverte des pairs par diffusion UDP (annonce de présence uniquement, aucune
/// écriture de fichier à ce stade). Transfert réel par TCP, port fixe.</summary>
public static class Program
{
    private const int DiscoveryPort = 51515;
    private const int TransferPort = 51516;
    private static readonly string ReceivedFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "Windows12Share");

    private static ObservableCollection<PeerInfo> _peers = new();
    private static ListBox? _peerList;
    private static Dispatcher? _uiDispatcher;

    private record PeerInfo(string Name, string Address);

    [STAThread]
    public static void Main()
    {
        Directory.CreateDirectory(ReceivedFolder);

        var app = new Application();
        var window = BuildWindow();
        _uiDispatcher = window.Dispatcher;

        var cts = new CancellationTokenSource();
        var discoveryThread = new Thread(() => RunDiscovery(cts.Token)) { IsBackground = true };
        discoveryThread.Start();
        var serverThread = new Thread(() => RunTransferServer(cts.Token)) { IsBackground = true };
        serverThread.Start();

        window.Closed += (_, _) => cts.Cancel();
        app.Run(window);
    }

    private static Window BuildWindow()
    {
        var root = new Grid { Background = new SolidColorBrush(Color.FromRgb(0x14, 0x10, 0x1F)) };
        var stack = new StackPanel { Margin = new Thickness(24) };
        root.Children.Add(stack);

        stack.Children.Add(new TextBlock
        {
            Text = "Partage local Windows 12",
            FontSize = 22, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White,
            Margin = new Thickness(0, 0, 0, 16),
        });
        stack.Children.Add(new TextBlock
        {
            Text = "Appareils détectés sur ce réseau :",
            FontSize = 13, Foreground = Brushes.White, Margin = new Thickness(0, 0, 0, 8),
        });

        _peerList = new ListBox { Height = 200, ItemsSource = _peers, DisplayMemberPath = "Name" };
        stack.Children.Add(_peerList);

        var sendButton = new Button
        {
            Content = "Envoyer un fichier à l'appareil sélectionné",
            Margin = new Thickness(0, 16, 0, 0),
            Padding = new Thickness(16, 8, 16, 8),
        };
        sendButton.Click += (_, _) => OnSendClicked();
        stack.Children.Add(sendButton);

        stack.Children.Add(new TextBlock
        {
            Text = $"Fichiers reçus (après acceptation) : {ReceivedFolder}",
            FontSize = 11, Foreground = new SolidColorBrush(Color.FromArgb(0x99, 0xFF, 0xFF, 0xFF)),
            Margin = new Thickness(0, 16, 0, 0), TextWrapping = TextWrapping.Wrap,
        });

        return new Window
        {
            Content = root, Width = 480, Height = 420,
            Title = "Windows 12 - Partage local",
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
        };
    }

    private static void OnSendClicked()
    {
        if (_peerList?.SelectedItem is not PeerInfo peer)
        {
            MessageBox.Show("Sélectionnez d'abord un appareil dans la liste.", "Windows 12 - Partage local");
            return;
        }
        var dialog = new Microsoft.Win32.OpenFileDialog();
        if (dialog.ShowDialog() != true) return;

        try
        {
            SendFile(peer.Address, dialog.FileName);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Échec de l'envoi : {ex.Message}", "Windows 12 - Partage local");
        }
    }

    private static void SendFile(string address, string filePath)
    {
        using var client = new TcpClient();
        client.Connect(address, TransferPort);
        using var stream = client.GetStream();
        using var writer = new BinaryWriter(stream);

        var senderName = Environment.MachineName;
        var fileName = Path.GetFileName(filePath);
        var fileInfo = new FileInfo(filePath);

        writer.Write(senderName);
        writer.Write(fileName);
        writer.Write(fileInfo.Length);
        writer.Flush();

        // Attend la réponse d'acceptation AVANT d'envoyer le moindre octet du fichier.
        using var reader = new BinaryReader(stream);
        bool accepted = reader.ReadBoolean();
        if (!accepted) return;

        using var fs = File.OpenRead(filePath);
        fs.CopyTo(stream);
    }

    private static void RunTransferServer(CancellationToken token)
    {
        TcpListener? listener = null;
        try
        {
            listener = new TcpListener(IPAddress.Any, TransferPort);
            listener.Start();
            while (!token.IsCancellationRequested)
            {
                if (!listener.Pending())
                {
                    Thread.Sleep(200);
                    continue;
                }
                using var client = listener.AcceptTcpClient();
                HandleIncomingTransfer(client);
            }
        }
        catch
        {
            // Non-fatal : port déjà utilisé, pare-feu, ou réseau indisponible — le
            // partage local reste un bonus, jamais bloquant pour le reste de l'app.
        }
        finally
        {
            listener?.Stop();
        }
    }

    private static void HandleIncomingTransfer(TcpClient client)
    {
        using var stream = client.GetStream();
        using var reader = new BinaryReader(stream);

        // Lecture de l'EN-TÊTE SEULEMENT : aucune donnée de fichier n'est lue ici.
        string senderName = reader.ReadString();
        string fileName = reader.ReadString();
        long fileSize = reader.ReadInt64();

        bool accepted = false;
        var waitHandle = new ManualResetEventSlim(false);
        _uiDispatcher?.Invoke(() =>
        {
            var result = MessageBox.Show(
                $"{senderName} veut vous envoyer \"{fileName}\" ({fileSize / 1024.0:F0} Ko).\n\nAccepter ?",
                "Windows 12 - Partage local", MessageBoxButton.YesNo, MessageBoxImage.Question);
            accepted = result == MessageBoxResult.Yes;
            waitHandle.Set();
        });
        waitHandle.Wait();

        using var writer = new BinaryWriter(stream);
        writer.Write(accepted);
        writer.Flush();

        if (!accepted) return;

        // Les données du fichier ne sont lues et écrites sur disque QU'APRÈS ce point.
        var safeName = string.Join("_", fileName.Split(Path.GetInvalidFileNameChars()));
        var destPath = Path.Combine(ReceivedFolder, safeName);
        using var fs = File.Create(destPath);
        long remaining = fileSize;
        var buffer = new byte[81920];
        while (remaining > 0)
        {
            int read = stream.Read(buffer, 0, (int)Math.Min(buffer.Length, remaining));
            if (read <= 0) break;
            fs.Write(buffer, 0, read);
            remaining -= read;
        }
    }

    private static void RunDiscovery(CancellationToken token)
    {
        try
        {
            using var udp = new UdpClient();
            udp.EnableBroadcast = true;
            udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            udp.Client.Bind(new IPEndPoint(IPAddress.Any, DiscoveryPort));

            var announceThread = new Thread(() => AnnouncePresence(token)) { IsBackground = true };
            announceThread.Start();

            while (!token.IsCancellationRequested)
            {
                if (udp.Available == 0) { Thread.Sleep(200); continue; }
                var remote = new IPEndPoint(IPAddress.Any, 0);
                var data = udp.Receive(ref remote);
                var message = Encoding.UTF8.GetString(data);
                if (!message.StartsWith("WINDOWS12SHARE:")) continue;
                var name = message.Substring("WINDOWS12SHARE:".Length);
                if (name == Environment.MachineName) continue;

                var address = remote.Address.ToString();
                _uiDispatcher?.Invoke(() =>
                {
                    if (!_peers.Any(p => p.Address == address))
                    {
                        _peers.Add(new PeerInfo(name, address));
                    }
                });
            }
        }
        catch
        {
            // Non-fatal : la découverte réseau est un bonus, jamais bloquant.
        }
    }

    private static void AnnouncePresence(CancellationToken token)
    {
        try
        {
            using var udp = new UdpClient();
            udp.EnableBroadcast = true;
            var endpoint = new IPEndPoint(IPAddress.Broadcast, DiscoveryPort);
            var payload = Encoding.UTF8.GetBytes("WINDOWS12SHARE:" + Environment.MachineName);
            while (!token.IsCancellationRequested)
            {
                udp.Send(payload, payload.Length, endpoint);
                Thread.Sleep(3000);
            }
        }
        catch
        {
            // Non-fatal.
        }
    }
}
