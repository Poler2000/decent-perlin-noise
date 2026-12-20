// See https://aka.ms/new-console-template for more information

using BenchmarkDotNet.Running;
using DecentPerlinNoise.Benchmark;

BenchmarkRunner.Run<PerlinNoiseGeneratorBenchmark>();
