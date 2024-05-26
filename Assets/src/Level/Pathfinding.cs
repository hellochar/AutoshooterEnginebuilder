using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Priority_Queue;
using System;
using System.Linq;

internal class Pathfinding {
  internal static List<Vector2Int> FindPath(TileBase[,] tiles, Vector2Int pos1, Vector2Int pos2, Func<Vector2Int, int> CostFn, Func<Vector2Int, bool> NeighborPredicate = null) {
    // A* pathfinding
    int width = tiles.GetLength(0);
    int height = tiles.GetLength(1);

    // Create a 2D array to store the cost of each tile
    int[,] cost = new int[width, height];

    // Create a 2D array to store the parent tile for each tile
    Vector2Int[,] parent = new Vector2Int[width, height];

    // Create a priority queue to store the open tiles
    // TODO move to FastPriorityQueue https://github.com/BlueRaja/High-Speed-Priority-Queue-for-C-Sharp/wiki/Using-the-FastPriorityQueue
    // FastPriorityQueue<Vector2Int> openTiles = new FastPriorityQueue<Vector2Int>();
    SimplePriorityQueue<Vector2Int> openTiles = new ();

    // Create a set to store the closed tiles
    HashSet<Vector2Int> closedTiles = new HashSet<Vector2Int>();

    // Initialize the cost array with infinity values
    for (int x = 0; x < width; x++) {
      for (int y = 0; y < height; y++) {
        cost[x, y] = int.MaxValue;
      }
    }

    // Set the cost of the starting position to 0
    cost[pos1.x, pos1.y] = 0;

    // Add the starting position to the open tiles
    openTiles.Enqueue(pos1, 0);

    // Start the A* algorithm
    while (openTiles.Count > 0) {
      // Get the tile with the lowest cost from the open tiles
      Vector2Int currentTile = openTiles.Dequeue();

      // Check if we have reached the destination tile
      if (currentTile == pos2) {
        // Reconstruct the path from the destination tile to the starting tile
        List<Vector2Int> path = new List<Vector2Int>();
        while (currentTile != pos1) {
          path.Add(currentTile);
          currentTile = parent[currentTile.x, currentTile.y];
        }
        path.Add(pos1);
        path.Reverse();
        return path;
      }

      // Add the current tile to the closed tiles
      closedTiles.Add(currentTile);

      // Get the neighbors of the current tile
      IEnumerable<Vector2Int> neighbors = GetNeighbors(currentTile, width, height);
      // Process each neighbor
      foreach (Vector2Int neighbor in neighbors) {
        // Check if the neighbor is a valid tile
        if (IsValidTile(neighbor, width, height) && !closedTiles.Contains(neighbor) && (NeighborPredicate?.Invoke(neighbor) ?? true)) {
          // Calculate the cost to reach the neighbor tile
          int newCost = cost[currentTile.x, currentTile.y] + CostFn(neighbor);

          // Check if the new cost is lower than the current cost of the neighbor tile
          if (newCost < cost[neighbor.x, neighbor.y]) {
            // Update the cost and parent of the neighbor tile
            cost[neighbor.x, neighbor.y] = newCost;
            parent[neighbor.x, neighbor.y] = currentTile;

            // Calculate the heuristic value (Manhattan distance) for the neighbor tile
            int heuristic = Mathf.Abs(neighbor.x - pos2.x) + Mathf.Abs(neighbor.y - pos2.y);

            // Calculate the priority (cost + heuristic) for the neighbor tile
            int priority = newCost + heuristic;

            // Add the neighbor tile to the open tiles
            openTiles.Enqueue(neighbor, priority);
          }
        }
      }
    }

    // No path found
    return null;
  }

  private static IEnumerable<Vector2Int> GetNeighbors(Vector2Int tile, int width, int height) {

    // Check the top neighbor
    if (tile.y < height - 1) {
      yield return new Vector2Int(tile.x, tile.y + 1);
    }

    // Check the right neighbor
    if (tile.x < width - 1) {
      yield return new Vector2Int(tile.x + 1, tile.y);
    }

    // Check the bottom neighbor
    if (tile.y > 0) {
      yield return new Vector2Int(tile.x, tile.y - 1);
    }

    // Check the left neighbor
    if (tile.x > 0) {
      yield return new Vector2Int(tile.x - 1, tile.y);
    }
  }

  private static bool IsValidTile(Vector2Int tile, int width, int height) {
    return tile.x >= 0 && tile.x < width && tile.y >= 0 && tile.y < height;
  }
}
