using System.Drawing;

namespace DecentPerlinNoise.Visualisation;

public class NoiseVisualiser(IPalette palette)
{
  public bool SaveAsPng(float[] values, int width, int height, string path)
  {
    using var bitmap = new Bitmap(width, height);
    for (var y = 0; y < height; ++y)
    {
      for (var x = 0; x < width; ++x)
      {
        var paletteColour = palette.GetColourForValue(values[y * width + x]);
        bitmap.SetPixel(x, y, paletteColour);
      }  
    }

    var finalPath = Path.GetExtension(path) == "png" 
      ? path 
      : $"{path}.png";
    bitmap.Save(finalPath);

    return true;
  }
}