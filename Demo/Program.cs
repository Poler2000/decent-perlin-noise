using DecentPerlinNoise.Generation;
using DecentPerlinNoise.Visualisation;
using DecentPerlinNoise.Visualisation.Palettes;

const int Width = 1024;
const int Height = 1024;
var generator = new PerlinNoiseGenerator(43640);

var noise = generator.Generate2DNoiseWithOctaves(
  Width, 
  Height, 
  initialFrequency: 0.01f, 
  initialAmplitude: 1f, 
  octaves: 5,
  offsetX: 100,
  offsetY: 100);

var visualiserBlackAndWhite = new NoiseVisualiser(new BlackAndWhitePalette());
var visualiserHeat = new NoiseVisualiser(new HeatPalette());
var visualiserTerrain = new NoiseVisualiser(new TerrainPalette());

visualiserBlackAndWhite.SaveAsPng(noise, Width, Height, "black_white");
visualiserHeat.SaveAsPng(noise, Width, Height, "heat");
visualiserTerrain.SaveAsPng(noise, Width, Height, "terrain");