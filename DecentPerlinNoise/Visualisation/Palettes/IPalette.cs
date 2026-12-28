using System.Drawing;

namespace DecentPerlinNoise.Visualisation.Palettes;

public interface IPalette
{
  Color GetColourForValue(float value);
}