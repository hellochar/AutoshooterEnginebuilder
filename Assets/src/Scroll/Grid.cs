using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

using T = Entity;

[System.Serializable]
public class Grid {
  private static readonly Vector2Int[] FOUR_CONNECTED = new Vector2Int[] {
    Vector2Int.up,
    Vector2Int.left,
    Vector2Int.right,
    Vector2Int.down,
  };
  private static readonly Vector2Int[] FOUR_CONNECTED_WITH_SELF = new Vector2Int[] {
    Vector2Int.up,
    Vector2Int.left,
    Vector2Int.zero,
    Vector2Int.right,
    Vector2Int.down,
  };
  public int width;
  public int height;
  // pos -> entity
  private T[] grid;
  private List<T> entities;

  public IEnumerable<T> Entities => entities;

  public Grid(int width, int height) {
    this.width = width;
    this.height = height;
    grid = new T[width * height];
    entities = new List<T>();
  }

  public T this[int x, int y] {
    get => grid[y * width + x];
    set => grid[y * width + x] = value;
  }

  public T this[Vector2Int pos] {
    get => this[pos.x, pos.y];
    set => this[pos.x, pos.y] = value;
  }

  public bool InBounds(Vector2Int pos) {
    return pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height;
  }

  public bool IsOccupied(Vector2Int pos) {
    return this[pos] != null;
  }

  public event System.Action<T> OnAdded;
  public event System.Action<T> OnRemoved;

  public bool Add(T entity) {
    if (InBounds(entity.position) && !IsOccupied(entity.position)) {
      this[entity.position] = entity;
      entities.Add(entity);
      OnAdded?.Invoke(entity);
      return true;
    }
    return false;
  }

  internal void Move(T entity, Vector2Int newPos) {
    // remove then add, to trigger events
    if (Remove(entity)) {
      entity.position = newPos;
      Add(entity);
    }
  }

  public bool Remove(T entity) {
    if (entities.Contains(entity)) {
      this[entity.position] = default;
      entities.Remove(entity);
      OnRemoved?.Invoke(entity);
      return true;
    }
    return false;
  }

  public IEnumerable<T> AdjacentEntities(Vector2Int pos) {
    // only 4 directions and self
    foreach (var direction in FOUR_CONNECTED_WITH_SELF) {
      var newPos = pos + direction;
      if (InBounds(newPos) && IsOccupied(newPos)) {
        yield return this[newPos];
      }
    }
  }

  public IEnumerable<Vector2Int> BreadthFirstSearch(Vector2Int start, Func<Vector2Int, bool> predicate) {
    var visited = new HashSet<Vector2Int>();
    var queue = new Queue<Vector2Int>();
    queue.Enqueue(start);
    while (queue.Count > 0) {
      var pos = queue.Dequeue();
      if (visited.Contains(pos)) {
        continue;
      }
      visited.Add(pos);
      if (predicate(pos)) {
        yield return pos;
        foreach (var direction in FOUR_CONNECTED) {
          var newPos = pos + direction;
          if (InBounds(newPos)) {
            queue.Enqueue(newPos);
          }
        }
      }
    }
  }

  class GridAdjacentEntitySpellContext : ISpellContext {
    Grid grid;
    Vector2Int position;

    public GridAdjacentEntitySpellContext(Grid grid, Vector2Int position) {
      this.grid = grid;
      this.position = position;
    }

    public SpellModifierList Modifiers {
      get {
        var modifiers = new SpellModifierList();
        foreach (var entity in grid.AdjacentEntities(position)) {
          if (entity.modifier != null) {
            modifiers.Add(entity.modifier);
          }
        }
        return modifiers;
      }
    }
  }

  internal ISpellContext MakeAdjacentEntitySpellContext(Vector2Int position) {
    return new GridAdjacentEntitySpellContext(this, position);
  }
}

[System.Serializable]
public class Entity {
  public Vector2Int position;
  public int level = 1;
  [NonSerialized]
  Grid grid;
  public Spell spell;
  public SpellModifier modifier;

  public Sprite Icon => spell?.icon ?? modifier?.icon;
  public string Name => spell?.name ?? modifier?.name;

  internal void ApplyReward(SpellModifier reward) {
    level += 1;
    if (modifier == null) {
      modifier = ScriptableObject.CreateInstance<SpellModifier>();
    }
    modifier.Merge(reward);
  }
}
