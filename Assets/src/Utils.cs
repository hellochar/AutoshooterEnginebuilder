using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Utils {
  public static float MapLinear(float value, float from1, float to1, float from2, float to2) {
    return from2 + (value - from1) * (to2 - from2) / (to1 - from1);
  }

  public static Vector2 xy(this Vector3 v) {
    return new Vector2(v.x, v.y);
  }

  public static Vector3 z(this Vector2 v, float z = 0) {
    return new Vector3(v.x, v.y, z);
  }

  public static T PickRandom<T>(this T[] array) {
    return array[Random.Range(0, array.Length)];
  }

  public static T PickRandom<T>(this IEnumerable<T> enumerable) {
    return enumerable.ElementAtOrDefault(Random.Range(0, enumerable.Count()));
  }

  public static IEnumerable<T> PickRandom<T>(this IEnumerable<T> enumerable, int Count) {
    return enumerable.OrderBy(x => Random.value).Take(Count);
  }

  public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> source) {
    T[] elements = source.ToArray();
    // Note i > 0 to avoid final pointless iteration
    for (int i = elements.Length - 1; i > 0; i--) {
      // Swap element "i" with a random earlier element it (or itself)
      int swapIndex = Random.Range(0, i + 1);
      yield return elements[swapIndex];
      elements[swapIndex] = elements[i];
      // we don't actually perform the swap, we can forget about the
      // swapped element because we already returned it.
    }

    // there is one item remaining that was not returned - we return it now
    yield return elements[0];
  }

  public static IEnumerable<IEnumerable<T>> Permutations<T>(this IEnumerable<T> list) {
    return list.Permutations(list.Count());
  }

  public static IEnumerable<IEnumerable<T>> Permutations<T>(this IEnumerable<T> list, int length) {
    if (length == 1) return list.Select(t => new T[] { t });

    return list.Permutations(length - 1)
        .SelectMany(t => list.Where(e => !t.Contains(e)),
            (t1, t2) => t1.Concat(new T[] { t2 }));
  }
}
