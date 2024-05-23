using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

internal class PoissonDiscSampling {
  internal static IEnumerable<Vector2> Generate(float minDist, Vector2 min, Vector2 max, int numSamples) {
    List<Vector2> samples = new List<Vector2>();
    List<Vector2> activeSamples = new List<Vector2>();

    float cellSize = minDist / Mathf.Sqrt(2);
    int[,] grid = new int[Mathf.CeilToInt((max.x - min.x) / cellSize), Mathf.CeilToInt((max.y - min.y) / cellSize)];

    Vector2 initialSample = new Vector2(Random.Range(min.x, max.x), Random.Range(min.y, max.y));
    samples.Add(initialSample);
    activeSamples.Add(initialSample);
    grid[Mathf.FloorToInt(initialSample.x / cellSize), Mathf.FloorToInt(initialSample.y / cellSize)] = samples.Count;

    while (activeSamples.Count > 0 && samples.Count < numSamples) {
      int randomIndex = Random.Range(0, activeSamples.Count);
      Vector2 currentSample = activeSamples[randomIndex];
      bool foundValidSample = false;

      for (int i = 0; i < numSamples; i++) {
        float angle = Random.Range(0, Mathf.PI * 2);
        float radius = Random.Range(minDist, minDist * 2);
        Vector2 newSample = currentSample + new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);

        if (IsValidSample(newSample, min, max, samples, minDist, cellSize, grid)) {
          samples.Add(newSample);
          activeSamples.Add(newSample);
          grid[Mathf.FloorToInt(newSample.x / cellSize), Mathf.FloorToInt(newSample.y / cellSize)] = samples.Count;
          foundValidSample = true;
          break;
        }
      }

      if (!foundValidSample) {
        activeSamples.RemoveAt(randomIndex);
      }
    }

    return samples;
  }

  private static bool IsValidSample(Vector2 sample, Vector2 min, Vector2 max, List<Vector2> samples, float minDist, float cellSize, int[,] grid) {
    if (sample.x >= min.x && sample.x < max.x && sample.y >= min.y && sample.y < max.y) {
      int cellX = Mathf.FloorToInt(sample.x / cellSize);
      int cellY = Mathf.FloorToInt(sample.y / cellSize);

      int startX = Mathf.Max(0, cellX - 2);
      int startY = Mathf.Max(0, cellY - 2);
      int endX = Mathf.Min(cellX + 2, grid.GetLength(0) - 1);
      int endY = Mathf.Min(cellY + 2, grid.GetLength(1) - 1);

      for (int x = startX; x <= endX; x++) {
        for (int y = startY; y <= endY; y++) {
          int index = grid[x, y] - 1;
          if (index != -1) {
            float dist = Vector2.Distance(sample, samples[index]);
            if (dist < minDist) {
              return false;
            }
          }
        }
      }

      return true;
    }

    return false;
  }
}
