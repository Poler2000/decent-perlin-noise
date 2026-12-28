using System.Drawing;

namespace DecentPerlinNoise.Visualisation.Palettes;

public class HeatPalette : IPalette
{
  public Color GetColourForValue(float value)
  {
    var normalizedValue = (int)(MathF.Max(0f, MathF.Min(1f, (value + 1) / 2)) * 255);
    return Color.FromArgb(normalizedValue, 0, 255 - normalizedValue);
  }
}