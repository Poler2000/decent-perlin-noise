using System.Drawing;
using DecentPerlinNoise.Visualisation;
using DecentPerlinNoise.Visualisation.Palettes;
using SkiaSharp;

namespace DecentPerlinNoise.Test.Visualisation;

public class NoiseVisualiserTests
{
  [Fact]
  public void SaveAsPng_WritesPaletteWithCorrectColours()
  {
    var directory = CreateTemporaryDirectory();
    try
    {
      var path = Path.Combine(directory, "noise");
      var palette = new TestPalette();
      var visualiser = new NoiseVisualiser(palette);

      visualiser.SaveAsPng([1f, 2f, 3f, 4f], 2, 2, path);

      using var bitmap = SKBitmap.Decode($"{path}.png");
      Assert.NotNull(bitmap);
      Assert.Equal(2, bitmap.Width);
      Assert.Equal(2, bitmap.Height);
      Assert.Equal(new SKColor(10, 20, 30), bitmap.GetPixel(0, 0));
      Assert.Equal(new SKColor(40, 50, 60), bitmap.GetPixel(1, 0));
      Assert.Equal(new SKColor(70, 80, 90), bitmap.GetPixel(0, 1));
      Assert.Equal(new SKColor(100, 110, 120), bitmap.GetPixel(1, 1));
      Assert.Equal(new[] { 1f, 2f, 3f, 4f }, palette.Values);
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  [Fact]
  public void SaveAsPng_PathAlreadyHasPngExtension_DoesNotAppendAnotherExtension()
  {
    var directory = CreateTemporaryDirectory();
    try
    {
      var path = Path.Combine(directory, "noise.png");
      var visualiser = new NoiseVisualiser(new TestPalette());

      visualiser.SaveAsPng([1f], 1, 1, path);

      Assert.True(File.Exists(path));
      Assert.False(File.Exists($"{path}.png"));
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  private static string CreateTemporaryDirectory()
  {
    var directory = Path.Combine(Path.GetTempPath(), $"NoiseVisualiserTests-{Guid.NewGuid():N}");
    Directory.CreateDirectory(directory);
    return directory;
  }

  private sealed class TestPalette : IPalette
  {
    private static readonly Color[] Colours =
    [
      Color.FromArgb(10, 20, 30),
      Color.FromArgb(40, 50, 60),
      Color.FromArgb(70, 80, 90),
      Color.FromArgb(100, 110, 120)
    ];

    public List<float> Values { get; } = [];

    public Color GetColourForValue(float value)
    {
      Values.Add(value);
      return Colours[(int)value - 1];
    }
  }
}