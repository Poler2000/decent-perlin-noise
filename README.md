# decent-data-generator
[![Build and test](https://github.com/Poler2000/decent-perlin-noise/actions/workflows/ci.yml/badge.svg)](https://github.com/Poler2000/decent-perlin-noise/actions/workflows/ci.yml)

<img src="img/black_white.png" alt="noise" width="512"/>

Hello, this is a library containing a decent Perlin noise generator.

You can use to generate textures, terrain and more!

Partially based on this great article, consider checking it out: https://rtouti.github.io/graphics/perlin-noise-algorithm

## Pros:

- Simple to use
- Quite fast (utilises SIMD and parrallel processing)
- Supports octaves out of the box
- Well tested
- Simple visualisation tool included

## Usage

Single value:

```csharp
var generator = new PerlinNoiseGenerator(420);
var value = generator.Generate2DNoiseValue(x: 34, y: 45);
```

2D Noise:

```csharp
const int Width = 1024;
const int Height = 1024;
var generator = new PerlinNoiseGenerator(420);

var noise = generator.Generate2DNoise(Width, Height, frequency: 0.005f);
```

2D Noise with octaves:

```csharp
var noise = generator.Generate2DNoiseWithOctaves(
  Width,
  Height,
  initialFrequency: 0.005f,
  initialAmplitude: 1f,
  octaves: 4,
  persistence: 0.3f,
  offsetX: 100,
  offsetY: 100);
```

Visualisation (You can use your own palette, or use one of the provided ones):

```csharp
var visualiserBlackAndWhite = new NoiseVisualiser(new BlackAndWhitePalette());
var visualiserHeat = new NoiseVisualiser(new HeatPalette());
var visualiserTerrain = new NoiseVisualiser(new TerrainPalette());

visualiserBlackAndWhite.SaveAsPng(noise, Width, Height, "black_white");
visualiserHeat.SaveAsPng(noise, Width, Height, "heat");
visualiserTerrain.SaveAsPng(noise, Width, Height, "terrain");
```
<img src="img/terrain.png" alt="noise" width="512"/>
