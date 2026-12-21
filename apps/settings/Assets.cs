using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FuraxSettings;

/// <summary>
/// Icônes/images extraites pixel par pixel de la vidéo concept (« Windows 12.1 »,
/// frames 444 s / 456 s) — embarquées dans l'app (voir Settings.csproj, LogicalName =
/// nom du fichier) et posées telles quelles pour coller à la vidéo.
/// </summary>
internal static class Assets
{
    private static readonly Dictionary<string, ImageSource> Cache = new();

    public static ImageSource Get(string name)
    {
        if (Cache.TryGetValue(name, out var cached))
        {
            return cached;
        }
        var asm = Assembly.GetExecutingAssembly();
        using var stream = asm.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException("asset manquant : " + name);
        var decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        var frame = decoder.Frames[0];
        frame.Freeze();
        Cache[name] = frame;
        return frame;
    }

    /// <summary>Pose une image à la position donnée (coordonnées du Canvas = pixels de la vidéo).</summary>
    public static Image Img(string name, double x, double y)
    {
        var src = Get(name);
        var img = new Image
        {
            Source = src,
            Width = src.Width,
            Height = src.Height,
            Stretch = Stretch.Fill,
        };
        RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
        Canvas.SetLeft(img, x);
        Canvas.SetTop(img, y);
        return img;
    }
}
