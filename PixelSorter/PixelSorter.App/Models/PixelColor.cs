namespace PixelSorter.App.Models;

/// <summary>
/// Immutable model representing a single pixel with its RGB color and computed HSL properties.
/// </summary>
public class PixelColor
{
    public byte R { get; }
    public byte G { get; }
    public byte B { get; }

    /// <summary>Hue in degrees [0, 360)</summary>
    public double Hue { get; }

    /// <summary>Saturation [0, 1]</summary>
    public double Saturation { get; }

    /// <summary>Lightness [0, 1]</summary>
    public double Lightness { get; }

    public PixelColor(byte r, byte g, byte b)
    {
        R = r;
        G = g;
        B = b;
        (Hue, Saturation, Lightness) = RgbToHsl(r, g, b);
    }

    private static (double hue, double saturation, double lightness) RgbToHsl(byte r, byte g, byte b)
    {
        double rn = r / 255.0, gn = g / 255.0, bn = b / 255.0;
        double max = Math.Max(rn, Math.Max(gn, bn));
        double min = Math.Min(rn, Math.Min(gn, bn));
        double delta = max - min;
        double l = (max + min) / 2.0;

        double s = 0.0;
        if (delta > 0.0001)
            s = delta / (1.0 - Math.Abs(2.0 * l - 1.0));

        double h = 0.0;
        if (delta > 0.0001)
        {
            if (Math.Abs(max - rn) < 0.0001)
                h = 60.0 * (((gn - bn) / delta) % 6.0);
            else if (Math.Abs(max - gn) < 0.0001)
                h = 60.0 * (((bn - rn) / delta) + 2.0);
            else
                h = 60.0 * (((rn - gn) / delta) + 4.0);
            if (h < 0) h += 360.0;
        }
        return (h, s, l);
    }

    public override string ToString() => $"RGB({R},{G},{B}) H={Hue:F1}°";
}
