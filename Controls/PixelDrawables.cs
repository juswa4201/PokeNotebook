using Microsoft.Maui.Graphics;

namespace PokeNotebook.Controls;

/// <summary>Classic hatching backdrop: sage-teal → pale cream → white with pixel dither bands.</summary>
public sealed class HatchBackdropDrawable : IDrawable
{
    private static readonly Color[] Bands =
    {
        Color.FromArgb("#6A9292"), Color.FromArgb("#7BA596"), Color.FromArgb("#8CB89C"),
        Color.FromArgb("#B4D1BA"), Color.FromArgb("#DCEAD8"), Color.FromArgb("#EEF5EC"), Color.FromArgb("#FFFFFF")
    };

    public void Draw(ICanvas canvas, RectF rect)
    {
        const float px = 4f;
        var bandHeight = rect.Height / Bands.Length;
        for (var i = 0; i < Bands.Length; i++)
        {
            var top = rect.Top + i * bandHeight;
            canvas.FillColor = Bands[i];
            canvas.FillRectangle(rect.Left, top, rect.Width, bandHeight + 1);

            // Checkerboard dither strip blending into the next band.
            if (i + 1 >= Bands.Length) continue;
            canvas.FillColor = Bands[i + 1];
            var ditherTop = top + bandHeight - px * 2;
            for (var row = 0; row < 2; row++)
                for (var x = rect.Left + (row % 2) * px; x < rect.Right; x += px * 2)
                    canvas.FillRectangle(x, ditherTop + row * px, px, px);
        }
    }
}

/// <summary>Dynamic 6-theme Gen 3/4 PC Box pixel wallpaper.</summary>
public sealed class PcBoxWallpaperView : GraphicsView
{
    public static readonly BindableProperty WallpaperIndexProperty = BindableProperty.Create(
        nameof(WallpaperIndex), typeof(int), typeof(PcBoxWallpaperView), 0,
        propertyChanged: (b, _, _) => ((PcBoxWallpaperView)b).Invalidate());

    public int WallpaperIndex
    {
        get => (int)GetValue(WallpaperIndexProperty);
        set => SetValue(WallpaperIndexProperty, value);
    }

    public PcBoxWallpaperView() => Drawable = new WallpaperDrawable(this);

    private sealed class WallpaperDrawable(PcBoxWallpaperView owner) : IDrawable
    {
        public void Draw(ICanvas canvas, RectF rect)
        {
            const float px = 3f;
            var theme = ((owner.WallpaperIndex % 6) + 6) % 6;
            switch (theme)
            {
                case 0: // Forest
                    canvas.FillColor = Color.FromArgb("#84C46C");
                    canvas.FillRectangle(rect);
                    var rng0 = new Random(7);
                    for (var y = rect.Top + 10; y < rect.Bottom; y += 26)
                        for (var x = rect.Left + rng0.Next(0, 20); x < rect.Right; x += 34 + rng0.Next(0, 14))
                        {
                            canvas.FillColor = Color.FromArgb("#5A9848");
                            canvas.FillRectangle(x, y, px, px * 2);
                            canvas.FillRectangle(x + px * 2, y - px, px, px * 3);
                            canvas.FillRectangle(x + px * 4, y, px, px * 2);
                            canvas.FillColor = Color.FromArgb("#A8D888");
                            canvas.FillRectangle(x + px, y + px * 2, px * 3, px);
                        }
                    break;
                case 1: // Beach
                    canvas.FillColor = Color.FromArgb("#68B8E8");
                    canvas.FillRectangle(rect.Left, rect.Top, rect.Width, rect.Height * 0.55f);
                    canvas.FillColor = Color.FromArgb("#E8D898");
                    canvas.FillRectangle(rect.Left, rect.Top + rect.Height * 0.55f, rect.Width, rect.Height * 0.45f);
                    canvas.FillColor = Color.FromArgb("#F8F8F8");
                    for (var x = rect.Left; x < rect.Right; x += 18)
                        canvas.FillRectangle(x, rect.Top + rect.Height * 0.54f + ((int)(x / 18) % 2) * 3, 12, 4);
                    break;
                case 2: // Cave
                    canvas.FillColor = Color.FromArgb("#987860");
                    canvas.FillRectangle(rect);
                    var rng2 = new Random(19);
                    for (var i = 0; i < 45; i++)
                    {
                        var x = rect.Left + rng2.Next(0, (int)rect.Width);
                        var y = rect.Top + rng2.Next(0, (int)rect.Height);
                        canvas.FillColor = i % 2 == 0 ? Color.FromArgb("#705440") : Color.FromArgb("#B89880");
                        canvas.FillRectangle(x, y, px * 2, px * 2);
                    }
                    break;
                case 3: // Snow
                    canvas.FillColor = Color.FromArgb("#B8E4F8");
                    canvas.FillRectangle(rect);
                    canvas.FillColor = Color.FromArgb("#FFFFFF");
                    var rng3 = new Random(31);
                    for (var i = 0; i < 32; i++)
                    {
                        var x = rect.Left + rng3.Next(6, (int)rect.Width - 6);
                        var y = rect.Top + rng3.Next(6, (int)rect.Height - 6);
                        canvas.FillRectangle(x - px, y, px * 3, px);
                        canvas.FillRectangle(x, y - px, px, px * 3);
                    }
                    break;
                case 4: // Desert
                    canvas.FillColor = Color.FromArgb("#E0C070");
                    canvas.FillRectangle(rect);
                    canvas.FillColor = Color.FromArgb("#C8A050");
                    for (var y = rect.Top + 18; y < rect.Bottom; y += 30)
                        for (var x = rect.Left; x < rect.Right; x += 24)
                            canvas.FillRectangle(x, y + ((int)(x / 24) % 2) * 3, 16, 3);
                    break;
                default: // Sky
                    canvas.FillColor = Color.FromArgb("#485898");
                    canvas.FillRectangle(rect);
                    var rng5 = new Random(43);
                    for (var i = 0; i < 36; i++)
                    {
                        var x = rect.Left + rng5.Next(4, (int)rect.Width - 4);
                        var y = rect.Top + rng5.Next(4, (int)rect.Height - 4);
                        canvas.FillColor = i % 3 == 0 ? Color.FromArgb("#FFF090") : Color.FromArgb("#FFFFFF");
                        canvas.FillRectangle(x, y, px, px);
                    }
                    break;
            }
        }
    }
}

/// <summary>Warm cream/gold checkered frame used by the Gen 3 Pokédex entry screen.</summary>
public sealed class CheckerFrameDrawable : IDrawable
{
    public void Draw(ICanvas canvas, RectF rect)
    {
        const float cell = 8f;
        var cream = Color.FromArgb("#F8E8B0");
        var gold = Color.FromArgb("#E8C878");
        for (var y = rect.Top; y < rect.Bottom; y += cell)
            for (var x = rect.Left; x < rect.Right; x += cell)
            {
                var odd = ((int)((x - rect.Left) / cell) + (int)((y - rect.Top) / cell)) % 2 == 1;
                canvas.FillColor = odd ? gold : cream;
                canvas.FillRectangle(x, y, cell, cell);
            }
    }
}

/// <summary>Pixel-stepped 6-axis base stat hexagon (HP, Atk, Def, Spe, SpD, SpA clockwise from top).</summary>
public sealed class StatHexagonView : GraphicsView
{
    public static readonly BindableProperty ValuesProperty = BindableProperty.Create(
        nameof(Values), typeof(IReadOnlyList<int>), typeof(StatHexagonView), null,
        propertyChanged: (b, _, _) => ((StatHexagonView)b).Invalidate());

    public IReadOnlyList<int>? Values
    {
        get => (IReadOnlyList<int>?)GetValue(ValuesProperty);
        set => SetValue(ValuesProperty, value);
    }

    public StatHexagonView() => Drawable = new HexDrawable(this);

    private sealed class HexDrawable(StatHexagonView owner) : IDrawable
    {
        private static readonly string[] Labels = { "HP", "ATK", "DEF", "SPE", "SP.DEF", "SP.ATK" };
        private const float Px = 3f;

        private static PointF Snap(PointF p) => new(MathF.Round(p.X / Px) * Px, MathF.Round(p.Y / Px) * Px);

        public void Draw(ICanvas canvas, RectF rect)
        {
            var values = owner.Values ?? new[] { 0, 0, 0, 0, 0, 0 };
            var cx = rect.Center.X;
            var cy = rect.Center.Y + 4;
            var radius = Math.Min(rect.Width, rect.Height) / 2f - 42f;
            if (radius <= 10) return;

            PointF Axis(int i, float r)
            {
                var angle = -MathF.PI / 2 + i * MathF.PI / 3;
                return Snap(new PointF(cx + r * MathF.Cos(angle), cy + r * MathF.Sin(angle)));
            }

            // Background rings
            for (var ring = 3; ring >= 1; ring--)
            {
                var path = new PathF();
                for (var i = 0; i < 6; i++)
                {
                    var p = Axis(i, radius * ring / 3f);
                    if (i == 0) path.MoveTo(p); else path.LineTo(p);
                }
                path.Close();
                canvas.FillColor = ring % 2 == 1 ? Color.FromArgb("#E8E8F0") : Color.FromArgb("#D0D4E4");
                canvas.FillPath(path);
                canvas.StrokeColor = Color.FromArgb("#9098B0");
                canvas.StrokeSize = 2;
                canvas.DrawPath(path);
            }

            canvas.StrokeColor = Color.FromArgb("#B0B8C8");
            for (var i = 0; i < 6; i++)
            {
                var p = Axis(i, radius);
                canvas.DrawLine(cx, cy, p.X, p.Y);
            }

            // Stat polygon (clean fill + crisp #2078B8 outline, no vertex dots)
            var stat = new PathF();
            for (var i = 0; i < 6; i++)
            {
                var v = i < values.Count ? values[i] : 0;
                var p = Axis(i, radius * Math.Clamp(v / 170f, 0.15f, 1f));
                if (i == 0) stat.MoveTo(p); else stat.LineTo(p);
            }
            stat.Close();
            canvas.FillColor = Color.FromArgb("#9938C8F0");
            canvas.FillPath(stat);
            canvas.StrokeColor = Color.FromArgb("#2078B8");
            canvas.StrokeSize = 3;
            canvas.StrokeLineJoin = LineJoin.Miter;
            canvas.DrawPath(stat);

            // Labels + values
            canvas.FontColor = Color.FromArgb("#383848");
            canvas.Font = new Microsoft.Maui.Graphics.Font("PokemonPixel");
            for (var i = 0; i < 6; i++)
            {
                var p = Axis(i, radius + 18);
                var v = i < values.Count ? values[i] : 0;
                canvas.FontSize = 10;
                canvas.DrawString(Labels[i], p.X - 30, p.Y - 13, 60, 12, HorizontalAlignment.Center, VerticalAlignment.Center);
                canvas.FontSize = 12;
                canvas.FontColor = Color.FromArgb("#1878C0");
                canvas.DrawString(v.ToString(), p.X - 30, p.Y - 1, 60, 13, HorizontalAlignment.Center, VerticalAlignment.Center);
                canvas.FontColor = Color.FromArgb("#383848");
            }
        }
    }
}
