using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Monstromatic.Views;

public sealed class FallenMonsterOverlay : Control
{
    private static readonly LinearGradientBrush Shade = new()
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
        GradientStops =
        [
            new GradientStop(Color.Parse("#A1120B14"), 0),
            new GradientStop(Color.Parse("#E2150913"), 0.48),
            new GradientStop(Color.Parse("#89110C14"), 1)
        ]
    };

    private static readonly Pen Rim = new(new SolidColorBrush(0xFF77505F), 1);
    private static readonly IBrush BoneColor = new SolidColorBrush(0xFFE0B5BA);
    private static readonly IBrush SkullColor = new SolidColorBrush(0xFFFFE9E0);
    private static readonly IBrush Shadow = new SolidColorBrush(0xFF3C202D);
    private static readonly Pen Outline = new(Shadow, 1.8);
    private static readonly Geometry Bone = Geometry.Parse(
        "M11,26 C10,22 6,21 4,24 C2,27 4,30 8,30 C5,33 7,37 11,36 " +
        "Q14,36 15,33 L49,53 C49,57 53,59 56,56 Q57,55 57,53 " +
        "C61,54 63,50 60,47 Q57,44 54,47 L16,26 C16,22 13,22 11,26 Z");
    private static readonly Geometry Skull = Geometry.Parse(
        "M32,3 C21,3 14,10 14,21 C14,28 17,33 22,35 L22,39 Q22,43 26,43 " +
        "H38 Q42,43 42,39 V35 C47,33 50,28 50,21 C50,10 43,3 32,3 Z");
    private static readonly Geometry Face = Geometry.Parse(
        "M18,21 Q18,18 21,19 L29,23 Q29,29 24,30 Q18,31 18,26 Z " +
        "M46,21 Q46,18 43,19 L35,23 Q35,29 40,30 Q46,31 46,26 Z " +
        "M32,27 L28.5,34 H35.5 Z");
    private static readonly Geometry Teeth = Geometry.Parse("M28,38 V43 M35,38 V43");
    private static readonly Matrix Mirror = Matrix.CreateScale(-1, 1) * Matrix.CreateTranslation(64, 0);

    public FallenMonsterOverlay() => IsHitTestVisible = false;

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var size = Bounds.Size;
        if (size.Width <= 1 || size.Height <= 1)
            return;

        context.DrawRectangle(Shade, Rim, new Rect(size).Deflate(0.5), 10, 10);

        // Scale within the arranged card, so the mark never changes a collapsed row's height.
        var scale = Math.Min(1.2, Math.Min((size.Height - 4) / 60, size.Width / 90));
        if (scale <= 0)
            return;
        var x = (size.Width - 64 * scale) / 2;
        var y = (size.Height - 60 * scale) / 2;
        using (context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(x, y)))
        {
            context.DrawGeometry(BoneColor, Outline, Bone);
            using (context.PushTransform(Mirror))
                context.DrawGeometry(BoneColor, Outline, Bone);
            context.DrawGeometry(SkullColor, Outline, Skull);
            context.DrawGeometry(Shadow, null, Face);
            context.DrawGeometry(null, Outline, Teeth);
        }
    }
}
