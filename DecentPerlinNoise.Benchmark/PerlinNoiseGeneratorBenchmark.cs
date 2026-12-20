using BenchmarkDotNet.Attributes;
using DecentPerlinNoise.Generation;

namespace DecentPerlinNoise.Benchmark;

[MemoryDiagnoser]
public class PerlinNoiseGeneratorBenchmark
{
  [Params(256, 1024, 4096)]
  public int Size;
  
  [Params(1, 4, 8)]
  public int Octaves;
  
  private readonly PerlinNoiseGenerator _generator = new(42);
  
  [Benchmark]
  public void Generate2DNoiseWithOctavesBenchmark()
  {
    _generator.Generate2DNoiseWithOctaves(Size, Size, 0.01f, 1, Octaves, 1);
  }
}