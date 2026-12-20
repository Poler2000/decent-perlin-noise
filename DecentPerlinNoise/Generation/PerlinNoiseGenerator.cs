using System.Buffers;
using System.Numerics;
using System.Runtime.Intrinsics;
using DecentPerlinNoise.Utils;

namespace DecentPerlinNoise.Generation;

public class PerlinNoiseGenerator : IPerlinNoiseGenerator
{
  private readonly int[] _permutation;

  private static readonly Vector2[] ConstVectors =
  [
    new(-1, -1),
    new(-1, 1),
    new(1, -1),
    new(1, 1),
  ];
  
  public PerlinNoiseGenerator(int? seed = null)
  {
    _permutation = Enumerable.Range(0, 256)
      .ToArray();
    FisherYates.Shuffle(_permutation, seed);
    
    // Duplicate the permutation table to avoid too many modulo operations - more for safety than performance, really.
    _permutation = _permutation
      .Concat(_permutation)
      .ToArray();
  }
  
  /// <inheritdoc />
  public float[] Generate2DNoise(int width, int height, float frequency, float offsetX = 0, float offsetY = 0)
  {
    ValidateParams(width, height);
    var output = new float[width * height];

    Parallel.For(0, height, y =>
    {
      for (var x = 0; x < width; x += Vector256<float>.Count)
      {
        var xCoords = Vector256.CreateSequence(x + offsetX, 1f) * frequency;
        var values = Generate2DNoiseValue(xCoords, (y + offsetY) * frequency);

        if (x + Vector256<float>.Count < width)
        {
          values.CopyTo(output, y * width + x);
        }
        else
        {
          for (var i = 0; i < Vector256<float>.Count && x + i < width; i++)
          {
            output[y * width + x + i] = values.GetElement(i);
          }
        }
      }
    });
    
    return output;
  }

  /// <inheritdoc />
  public float[] Generate2DNoiseWithOctaves(
    int width, 
    int height, 
    float initialFrequency,
    float initialAmplitude = 1,
    int octaves = 1,
    float persistence = 0.5f, 
    float offsetX = 0, 
    float offsetY = 0)
  {
    ValidateParams(width, height);
    var output = new float[width * height];

    Parallel.For(0, height, y =>
    {
      for (var x = 0; x < width; x += Vector256<float>.Count)
      {
        var amplitude = initialAmplitude;
        var frequency = initialFrequency;

        for (var octave = 0; octave < octaves; octave++)
        {
          var xCoords = Vector256.CreateSequence(x + offsetX, 1f) * frequency;
          var values = amplitude * Generate2DNoiseValue(xCoords, (y + offsetY) * frequency);
          
          var tmp = ArrayPool<float>.Shared.Rent(Vector256<float>.Count);
          values.CopyTo(tmp);
          for (var i = 0; i < Vector256<float>.Count && x + i < width; i++)
          {
            output[y * width + x + i] += tmp[i];
          }

          ArrayPool<float>.Shared.Return(tmp);

          amplitude *= persistence;
          frequency *= 2;
        }
      }
    });
    
    return output;
  }

  /// <inheritdoc />
  public float Generate2DNoiseValue(float x, float y)
  {
    var floorX = (int)Math.Floor(x);
    var cellX = floorX & 255;
    var floorY = (int)Math.Floor(y);
    var cellY = floorY & 255;
    
    var localX = x - floorX;
    var localY = y - floorY;
    
    var topLeft = new Vector2(localX, localY);
    var topRight = new Vector2(localX - 1 , localY);
    var bottomLeft = new Vector2(localX, localY - 1);
    var bottomRight = new Vector2(localX - 1, localY - 1);
    
    var topLeftGradient = GetGradientVector(cellX, cellY);
    var topRightGradient = GetGradientVector(cellX + 1, cellY);
    var bottomLeftGradient = GetGradientVector(cellX, cellY + 1);
    var bottomRightGradient = GetGradientVector(cellX + 1, cellY + 1);
    
    var topLeftProduct = Vector2.Dot(topLeft, topLeftGradient);
    var topRightProduct = Vector2.Dot(topRight, topRightGradient);
    var bottomLeftProduct = Vector2.Dot(bottomLeft, bottomLeftGradient);
    var bottomRightProduct = Vector2.Dot(bottomRight, bottomRightGradient);
    
    var u = Fade(localX);
    var v = Fade(localY);

    return Lerp(
      Lerp(topLeftProduct, topRightProduct, u),
      Lerp(bottomLeftProduct, bottomRightProduct, u),
      v);
  }

  /// <summary>
  /// Vectorized version of <see cref="Generate2DNoiseValue"/>.
  /// </summary>
  private Vector256<float> Generate2DNoiseValue(Vector256<float> xs, float y)
  {
    var vec255 = Vector256.Create(255);
    var floorXs = Vector256.Floor(xs);
    var cellXs = Vector256.ConvertToInt32(floorXs) & vec255;
    var floorY = (int)Math.Floor(y);
    var cellY = floorY & 255;
    
    var localXs = xs - floorXs;
    var localY = y - floorY;
    
    var (topLeftGradientX, topLeftGradientY)  = GetGradientVectors(GetGradientVectorIndices(cellXs, cellY));
    var (topRightGradientX, topRightGradientY) = GetGradientVectors(GetGradientVectorIndices(cellXs + Vector256.Create(1), cellY));
    var (bottomLeftGradientX, bottomLeftGradientY) = GetGradientVectors(GetGradientVectorIndices(cellXs, cellY + 1));
    var (bottomRightGradientX, bottomRightGradientY) = GetGradientVectors(GetGradientVectorIndices(cellXs + Vector256.Create(1), cellY + 1));
    
    var topLeftProduct = localXs * topLeftGradientX + localY * topLeftGradientY;
    var topRightProduct = (localXs - Vector256.Create(1f)) * topRightGradientX + localY * topRightGradientY;
    var bottomLeftProduct = localXs * bottomLeftGradientX + (localY - 1) * bottomLeftGradientY;
    var bottomRightProduct = (localXs - Vector256.Create(1f)) * bottomRightGradientX + (localY - 1f) * bottomRightGradientY;
    
    var u = Fade(localXs);
    var v = Fade(localY);

    return Lerp(
      Lerp(topLeftProduct, topRightProduct, u),
      Lerp(bottomLeftProduct, bottomRightProduct, u),
      Vector256.Create(v));
  }

  /// <summary>
  /// Get the gradient vectors for the appropriate cell corners.
  /// </summary>
  /// <param name="indices">Indices of the const vectors to retrieve</param>
  /// <returns>A pair of vectors for x and y components of the gradient</returns>
  private static (Vector256<float> topLeftGradientX, Vector256<float> topLeftGradientY) GetGradientVectors(Vector256<int> indices)
  {
    // a bit of bitwise magic
    // we want to get the const vectors values based on given indices (0-3)
    // 00 -> -1, -1
    // 01 -> -1, 1
    // 10 -> 1, -1
    // 11 -> 1, 1
    // so first bit for x, second for y
    var vec2F = Vector256.Create(2f);
    var vec1F = Vector256.Create(1f);
    var vec1Int = Vector256.Create(1);
    
    var gradientX = Vector256.ConvertToSingle(Vector256.ShiftRightLogical(indices, 1)) * vec2F - vec1F; // doesn't work
    var gradientY = Vector256.ConvertToSingle(indices & vec1Int) * vec2F - vec1F;
    
    return (gradientX, gradientY);
  }

  /// <summary>
  /// Get the indices of the gradient vectors for the appropriate cell corners.
  /// </summary>
  private Vector256<int> GetGradientVectorIndices(Vector256<int> xs, int y)
  {
    var firstLookup = GetPermutationValues(xs);
    var secondLookup = GetPermutationValues(firstLookup, y);
    return secondLookup & Vector256.Create(3);
  }
  
  /// <summary>
  /// Get values from the seeded permutation table.
  /// </summary>
  private Vector256<int> GetPermutationValues(Vector256<int> indices, int y = 0)
  {
    return Vector256.Create(
      _permutation[indices[0] + y], 
      _permutation[indices[1] + y],
      _permutation[indices[2] + y], 
      _permutation[indices[3] + y],
      _permutation[indices[4] + y],
      _permutation[indices[5] + y],
      _permutation[indices[6] + y],
      _permutation[indices[7] + y]);
  }
  
  /// <summary>
  /// Get the gradient vector for a given cell. Used for non-vectorized noise generation.
  /// </summary>
  private Vector2 GetGradientVector(int x, int y)
  {
    var vectorIndex = _permutation[(_permutation[x] + y)] & 3;
    return ConstVectors[vectorIndex];
  }

  /// <summary>
  /// Eases a vector of values between 0 and 1, using a fade function.
  /// </summary>
  /// <param name="t">Vector of values to Ease</param>
  /// <remarks>
  /// This will result in a smoother transition, with smaller values closer to 0 and larger values closer to 1.
  /// </remarks>
  private static Vector256<float> Fade(Vector256<float> t)
  {
    var six = Vector256.Create(6f);
    var fifteen = Vector256.Create(15f);
    var ten = Vector256.Create(10f);
    
    return ((six * t - fifteen) * t + ten) * t * t * t;
  }
  
  /// <summary>
  /// Eases a value between 0 and 1, using a fade function.
  /// </summary>
  /// <param name="t">Value to Ease</param>
  /// <remarks>
  /// This will result in a smoother transition, with smaller values closer to 0 and larger values closer to 1.
  /// </remarks>
  private static float Fade(float t)
  {
    return ((6 * t - 15) * t + 10) * t * t * t;
  }
  
  /// <summary>
  /// Interpolates linearly between two values using a given weight. Used for non-vectorized noise generation.
  /// </summary>
  private static float Lerp(float a, float b, float t)
  {
    return a + t * (b - a);
  }
  
  /// <summary>
  /// Interpolates linearly between two vectors using a given weight vector.
  /// </summary>
  private static Vector256<float> Lerp(Vector256<float> a, Vector256<float> b, Vector256<float> weight)
  {
    return Vector256.FusedMultiplyAdd(weight, b - a, a);
  }

  private void ValidateParams(int width, int height)
  {
    if (width <= 0 || height <= 0)
      throw new ArgumentException("Width and height must be greater than 0");
  }
}