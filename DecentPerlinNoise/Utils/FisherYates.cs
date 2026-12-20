namespace DecentPerlinNoise.Utils;

internal static class FisherYates
{
  public static void Shuffle<T>(T[] array, int? seed = null)
  {
    var rng = seed is not null 
      ? new Random(seed.Value) 
      : new Random();

    for (var i = array.Length - 1; i > 0; i--)
    {
      var j = rng.Next(i + 1);
      (array[i], array[j]) = (array[j], array[i]);
    }
  }
}