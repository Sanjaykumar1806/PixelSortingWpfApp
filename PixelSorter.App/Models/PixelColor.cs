namespace PixelSorter.App.Models;

/// <summary>
/// Represents a single pixel with ARGB color values and computed HSL/HSV properties.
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

    /// <summary>
    /// Converts RGB values to HSL color space.
    /// </summary>
    private static (double hue, double saturation, double lightness) RgbToHsl(byte r, byte g, byte b)
    {
        double rNorm = r / 255.0;
        double gNorm = g / 255.0;
        double bNorm = b / 255.0;

        double max = Math.Max(rNorm, Math.Max(gNorm, bNorm));
        double min = Math.Min(rNorm, Math.Min(gNorm, bNorm));
        double delta = max - min;

        double lightness = (max + min) / 2.0;

        double saturation = 0.0;
        if (delta > 0.0001)
        {
            saturation = delta / (1.0 - Math.Abs(2.0 * lightness - 1.0));
        }

        double hue = 0.0;
        if (delta > 0.0001)
        {
            if (Math.Abs(max - rNorm) < 0.0001)
                hue = 60.0 * (((gNorm - bNorm) / delta) % 6.0);
            else if (Math.Abs(max - gNorm) < 0.0001)
                hue = 60.0 * (((bNorm - rNorm) / delta) + 2.0);
            else
                hue = 60.0 * (((rNorm - gNorm) / delta) + 4.0);

            if (hue < 0) hue += 360.0;
        }

        return (hue, saturation, lightness);
    }

    public override string ToString() => $"RGB({R},{G},{B}) H={Hue:F1}°";
}
