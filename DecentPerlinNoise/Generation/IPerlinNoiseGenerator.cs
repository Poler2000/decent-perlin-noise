using System.Runtime.Intrinsics;

namespace DecentPerlinNoise.Generation;

public interface IPerlinNoiseGenerator
{
  /// <summary>
  /// Generates a 2D noise.
  /// </summary>
  /// <param name="width">number of positions in the x-axis of the noise.</param>
  /// <param name="height">number of positions in the y-axis of the noise.</param>
  /// <param name="frequency">Coordinate multiplier. Lower frequency = more "zoomed in" noise.</param>
  /// <param name="offsetX">Initial coordinate offset in the x-axis.</param>
  /// <param name="offsetY">Initial coordinate offset in the y-axis.</param>
  /// <returns>A float array filled with noise value. Use noise[y * width + x] to access a value at a given position.</returns>
  float[] Generate2DNoise(
    int width, 
    int height, 
    float frequency,
    float offsetX = 0f,
    float offsetY = 0f);
  
  /// <summary>
  /// Generates a 2D noise with multiple octaves.
  /// </summary>
  /// <param name="width">number of positions in the x-axis of the noise.</param>
  /// <param name="height">number of positions in the y-axis of the noise.</param>
  /// <param name="initialFrequency">Initial coordinate multiplier. Will be doubled with each octave. Lower frequency = more "zoomed in" noise.</param>
  /// <param name="initialAmplitude">Initial noise value multiplier. Will be multiplied by persistence with each octave.</param>
  /// <param name="octaves">Number of octaves. Each octave is generated with a higher frequency and lower amplitude than the previous one.</param>
  /// <param name="persistence">Multiplier for amplitude, applied with each octave.</param>
  /// <param name="offsetX">Initial coordinate offset in the x-axis.</param>
  /// <param name="offsetY">Initial coordinate offset in the y-axis.</param>
  /// <returns>A float array filled with noise value. Use noise[y * width + x] to access a value at a given position.</returns>
  float[] Generate2DNoiseWithOctaves(
    int width, 
    int height, 
    float initialFrequency,
    float initialAmplitude = 1,
    int octaves = 1,
    float persistence = 0.5f,
    float offsetX = 0f,
    float offsetY = 0f);
  
  /// <summary>
  /// Generates a single value from a 2D noise.
  /// </summary>
  float Generate2DNoiseValue(float x, float y);
}