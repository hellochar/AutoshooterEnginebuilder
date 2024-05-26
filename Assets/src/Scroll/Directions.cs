using UnityEngine;
using System.Linq;
using Random = System.Random;

public static class Directions {
  private static readonly Vector2Int U = Vector2Int.up;
  private static readonly Vector2Int D = Vector2Int.down;
  private static readonly Vector2Int L = Vector2Int.left;
  private static readonly Vector2Int R = Vector2Int.right;
  public static readonly Vector2Int[] FOUR_CONNECTED = { U, D, L, R };
  public static readonly Vector2Int[][] Permutations = FOUR_CONNECTED.Permutations().Select(x => x.ToArray()).ToArray();
  private static Random random = new ();
  public static Vector2Int[] GetRandomFourConnected() {
    return Permutations[random.Next(Permutations.Length)];
  }
}
