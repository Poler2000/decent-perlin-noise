using System.Drawing;

namespace DecentPerlinNoise.Visualisation.Palettes;

public class BlackAndWhitePalette : IPalette
{
  public Color GetColourForValue(float value)
  {
    var normalizedValue = (int)(MathF.Max(0f, MathF.Min(1f, (value + 1) / 2)) * 255);
    return Color.FromArgb(normalizedValue, normalizedValue, normalizedValue);
  }
}