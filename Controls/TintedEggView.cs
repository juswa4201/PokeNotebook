using System.Diagnostics;
using Microsoft.Maui.Graphics;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;

namespace PokeNotebook.Controls;

public sealed class TintedEggView : SKCanvasView
{
    public static readonly BindableProperty ImagePathProperty = BindableProperty.Create(nameof(ImagePath), typeof(string), typeof(TintedEggView), null, propertyChanged: OnImagePropertyChanged);
    public static readonly BindableProperty TintColorProperty = BindableProperty.Create(nameof(TintColor), typeof(Color), typeof(TintedEggView), null, propertyChanged: OnImagePropertyChanged);
    private SKBitmap? _bitmap;

    public string? ImagePath { get => (string?)GetValue(ImagePathProperty); set => SetValue(ImagePathProperty, value); }
    public Color? TintColor { get => (Color?)GetValue(TintColorProperty); set => SetValue(TintColorProperty, value); }

    private static void OnImagePropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var view = (TintedEggView)bindable;
        Debug.WriteLine($"TintedEggView property change: ImagePath='{view.ImagePath}', TintColor='{view.TintColor}'");
        view._bitmap?.Dispose();
        view._bitmap = null;
        if (!string.IsNullOrWhiteSpace(view.ImagePath) && File.Exists(view.ImagePath))
        {
            try
            {
                view._bitmap = SKBitmap.Decode(view.ImagePath);
                Debug.WriteLine($"TintedEggView decode result: {(view._bitmap is null ? "null" : "success")}");
            }
            catch (Exception ex) { Debug.WriteLine($"TintedEggView decode exception: {ex}"); }
        }
        else Debug.WriteLine("TintedEggView has no local image path or the file does not exist.");
        view.InvalidateSurface();
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        Debug.WriteLine($"TintedEggView layout size: {width}x{height}");
        InvalidateSurface();
    }

    protected override void OnPaintSurface(SKPaintSurfaceEventArgs e)
    {
        base.OnPaintSurface(e);
        e.Surface.Canvas.Clear(SKColors.Transparent);
        Debug.WriteLine($"TintedEggView canvas size: {e.Info.Width}x{e.Info.Height}; ImagePath='{ImagePath}'; TintColor='{TintColor}'");
        var bitmap = _bitmap;
        if (bitmap is not null)
        {
            var scale = Math.Min(e.Info.Width / (float)bitmap.Width, e.Info.Height / (float)bitmap.Height);
            var width = bitmap.Width * scale;
            var height = bitmap.Height * scale;
            var destination = new SKRect((e.Info.Width - width) / 2, (e.Info.Height - height) / 2, (e.Info.Width + width) / 2, (e.Info.Height + height) / 2);
            using var paint = new SKPaint { IsAntialias = true };
            if (TintColor is Color tint)
            {
                var color = new SKColor((byte)(tint.Red * 255), (byte)(tint.Green * 255), (byte)(tint.Blue * 255), (byte)(tint.Alpha * 255));
                paint.ColorFilter = SKColorFilter.CreateBlendMode(color, SKBlendMode.Modulate);
            }
            using var image = SKImage.FromBitmap(bitmap);
            e.Surface.Canvas.DrawImage(image, destination, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear), paint);
        }
    }

    private static SKColor ToSkColor(Color color)
        => new((byte)(color.Red * 255), (byte)(color.Green * 255), (byte)(color.Blue * 255), (byte)(color.Alpha * 255));

}
