using DecentPerlinNoise.Generation;
using Xunit;

namespace DecentPerlinNoise.Test.Generation;

public class PerlinNoiseGeneratorTests
{
  private readonly PerlinNoiseGenerator _generator = new(42);

  [Fact]
  public void Generate2DNoise_HappyDay_ReturnsCorrectNoiseSize()
  {
    const int Width = 100;
    const int Height = 50;

    var result = _generator.Generate2DNoise(Width, Height, frequency: 0.1f);

    Assert.Equal(Width * Height, result.Length);
  }

  [Fact]
  public void Generate2DNoise_HappyDay_ReturnsNoiseValuesInExpectedRange()
  {
    var result = _generator.Generate2DNoise(50, 50, frequency: 0.1f);

    Assert.All(result, value => Assert.InRange(value, -1f, 1f));
  }

  [Theory]
  [InlineData(0, 0)]
  [InlineData(-10, 10)]
  [InlineData(10, -10)]
  public void Generate2DNoise_InvalidSize_ThrowsArgumentException(int width, int height)
  {
    Assert.Throws<ArgumentException>(() => _generator.Generate2DNoise(width, height, frequency: 0.1f));
  }

  [Fact]
  public void Generate2DNoise_WithOffset_ProducesConsistentValues()
  {
    var initialNoise = _generator.Generate2DNoise(50, 50, frequency: 1f, offsetX: 0, offsetY: 0);
    var offsetNoise = _generator.Generate2DNoise(50, 50, frequency: 1f, offsetX: 10, offsetY: 15);

    // Coordinate (34, 18) without offset should be the same as (34 - 10, 18 - 15) = (24, 7)
    Assert.Equal(initialNoise[18 * 50 + 34], offsetNoise[7 * 50 + 24], precision: 5);
  }

  [Fact]
  public void Generate2DNoise_WithNegativeOffset_ProducesCyclicalValues()
  {
    var initialNoise = _generator.Generate2DNoise(50, 50, frequency: 1f, offsetX: 0, offsetY: 0);
    var offsetNoise = _generator.Generate2DNoise(50, 50, frequency: 1f, offsetX: -256, offsetY: 0);

    // Should be cyclical
    for (var i = 0; i < initialNoise.Length; i++)
    {
      Assert.Equal(initialNoise[i], offsetNoise[i], precision: 5);
    }
  }

  [Fact]
  public void Generate2DNoise_SameSeed_ProducesSameResults()
  {
    var generator1 = new PerlinNoiseGenerator(123);
    var generator2 = new PerlinNoiseGenerator(123);

    var result1 = generator1.Generate2DNoise(50, 50, frequency: 0.1f);
    var result2 = generator2.Generate2DNoise(50, 50, frequency: 0.1f);

    Assert.Equal(result1, result2);
  }

  [Fact]
  public void Generate2DNoise_DifferentSeed_ProducesDifferentResults()
  {
    var generator1 = new PerlinNoiseGenerator(123);
    var generator2 = new PerlinNoiseGenerator(456);

    var result1 = generator1.Generate2DNoise(50, 50, frequency: 0.1f);
    var result2 = generator2.Generate2DNoise(50, 50, frequency: 0.1f);

    Assert.NotEqual(result1, result2);
  }

  [Fact]
  public void Generate2DNoiseValue_ReturnsValidValue()
  {
    var result = _generator.Generate2DNoiseValue(5.5f, 3.2f);

    Assert.InRange(result, -1f, 1f);
  }

  [Fact]
  public void Generate2DNoiseWithOctaves_ReturnsCorrectArrayLength()
  {
    const int Width = 100;
    const int Height = 50;

    var result = _generator.Generate2DNoiseWithOctaves(Width, Height, initialFrequency: 0.1f, octaves: 3);

    Assert.Equal(Width * Height, result.Length);
  }

  [Fact]
  public void Generate2DNoiseWithOctaves_AllValuesInValidRange()
  {
    var result = _generator.Generate2DNoiseWithOctaves(50, 50, initialFrequency: 0.1f, octaves: 5);

    Assert.All(result, value => Assert.InRange(value, -2f, 2f)); // May exceed [-1, 1]
  }

  [Fact]
  public void Generate2DNoiseWithOctaves_MoreOctaves_ProducesMoreComplexNoise()
  {
    var result1 = _generator.Generate2DNoiseWithOctaves(50, 50, initialFrequency: 0.1f, octaves: 1);
    var result2 = _generator.Generate2DNoiseWithOctaves(50, 50, initialFrequency: 0.1f, octaves: 3);

    Assert.NotEqual(result1, result2);
  }
  
  [Theory]
  [InlineData(0, 0)]
  [InlineData(-10, 10)]
  [InlineData(10, -10)]
  public void Generate2DNoiseWithOctavesInvalidSize_ThrowsArgumentException(int width, int height)
  {
    Assert.Throws<ArgumentException>(() => _generator.Generate2DNoiseWithOctaves(width, height, initialFrequency: 0.1f));
  }
}