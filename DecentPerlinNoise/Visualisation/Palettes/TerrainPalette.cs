using System.Drawing;

namespace DecentPerlinNoise.Visualisation.Palettes;

public class TerrainPalette : IPalette
{
  private static readonly (float MaxHeight, Color Colur)[] ColourRanges =
  [
    (0.15f, Color.FromArgb(0x10, 0x30, 0x4F)),
    (0.3f, Color.FromArgb(0x00, 0x42, 0x81)),
    (0.4f, Color.FromArgb(0x5D, 0xA5, 0xE8)),
    (0.45f, Color.FromArgb(0x99, 0xCE, 0xFF)),
    (0.5f, Color.FromArgb(0xCC, 0xE6, 0xFF)),
    (0.55f, Color.FromArgb(0xFF, 0xF9, 0xCC)),
    (0.6f, Color.FromArgb(0x17, 0x81, 0x00)),
    (0.7f, Color.FromArgb(0x1B, 0x4F, 0x10)),
    (0.8f, Color.FromArgb(0x44, 0x66, 0x44)),
    (0.9f, Color.FromArgb(0x88, 0x88, 0x88)),
    (1f, Color.FromArgb(0xFF, 0xFF, 0xFF))
  ];
  
  public Color GetColourForValue(float value)
  {
    var normalizedValue = MathF.Max(0f, MathF.Min(1f, (value + 1) / 2));
    var colour = ColourRanges.FirstOrDefault(p => normalizedValue <= p.MaxHeight).Colur;
    return colour;
  }
}