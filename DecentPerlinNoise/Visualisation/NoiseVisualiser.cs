using System.Drawing;
using DecentPerlinNoise.Visualisation.Palettes;
using SkiaSharp;

namespace DecentPerlinNoise.Visualisation;

public class NoiseVisualiser(IPalette palette)
{
  public void SaveAsPng(float[] values, int width, int height, string path)
  {
    using var bitmap = new SKBitmap(width, height);
    for (var y = 0; y < height; ++y)
    {
      for (var x = 0; x < width; ++x)
      {
        var paletteColour = palette.GetColourForValue(values[y * width + x]);
        var pixelColour = new SKColor(
          paletteColour.R, 
          paletteColour.G, 
          paletteColour.B, 
          paletteColour.A);
        bitmap.SetPixel(x, y, pixelColour);
      }  
    }

    var finalPath = Path.GetExtension(path).Equals(".png", StringComparison.OrdinalIgnoreCase)
      ? path 
      : $"{path}.png";

    using var stream = File.OpenWrite(finalPath);
    bitmap.Encode(SKEncodedImageFormat.Png, 100).SaveTo(stream);
  }
}