using System.Drawing;

namespace DecentPerlinNoise.Visualisation;

public interface IPalette
{
  Color GetColourForValue(float value);
}