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
}
