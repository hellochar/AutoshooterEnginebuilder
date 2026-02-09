using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

using T = Entity;

[System.Serializable]
public class Grid {
  public static readonly Vector2Int[] FOUR_CONNECTED = new Vector2Int[] {
    Vector2Int.up,
    Vector2Int.left,
    Vector2Int.right,
    Vector2Int.down,
  };
  public static readonly Vector2Int[] FOUR_CONNECTED_WITH_SELF = new Vector2Int[] {
    Vector2Int.up,
    Vector2Int.left,
    Vector2Int.zero,
    Vector2Int.right,
    Vector2Int.down,
  };
  public static readonly Vector2Int[] EIGHT_CONNECTED = new Vector2Int[] {
    Vector2Int.up,
    Vector2Int.left,
    Vector2Int.right,
    Vector2Int.down,
    Vector2Int.up + Vector2Int.left,
    Vector2Int.up + Vector2Int.right,
    Vector2Int.down + Vector2Int.left,
    Vector2Int.down + Vector2Int.right,
  };
  public static readonly Vector2Int[] EIGHT_CONNECTED_WITH_SELF = new Vector2Int[] {
    Vector2Int.up,
    Vector2Int.left,
    Vector2Int.zero,
    Vector2Int.right,
    Vector2Int.down,
    Vector2Int.up + Vector2Int.left,
    Vector2Int.up + Vector2Int.right,
    Vector2Int.down + Vector2Int.left,
    Vector2Int.down + Vector2Int.right,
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

  public event System.Action<T> OnAdded;
  public event System.Action<T> OnRemoved;

  public bool CanAddAt(T entity, Vector2Int pos) {
    try {
      CheckAddAt(entity, pos);
      return true;
    } catch (PlayerFacingException) {
      return false;
    }
  }

  public void CheckAddAt(T entity, Vector2Int pos) {
    if (this[pos] != null) {
      throw new PlayerFacingException("Position already occupied");
    }

    if (!InBounds(pos)) {
      throw new PlayerFacingException("Out of bounds");
    }

    CheckPositionHarmonious(entity, pos);
  }

  public void CheckPositionHarmonious(T entity, Vector2Int pos) {
    // if the entity is a spell, disallow placement if 8-way adjacent to a different spell type
    if (entity.spell != null) {
      foreach (var direction in EIGHT_CONNECTED) {
        var newPos = pos + direction;
        if (!InBounds(newPos)) {
          continue;
        }
        var adjacentSpell = this[newPos]?.spell;
        if (adjacentSpell == null) {
          continue;
        }

        if (adjacentSpell != entity.spell) {
          throw new PlayerFacingException("Only spells of the same type can touch");
        }
      }
    }
  }

  public bool Add(T entity) {
    if (CanAddAt(entity, entity.position)) {
      entity.grid = this;
      this[entity.position] = entity;
      entities.Add(entity);
      clusterCache = null;
      OnAdded?.Invoke(entity);
      return true;
    }
    return false;
  }

  public void Move(T entity, Vector2Int newPos) {
    // remove then add, to trigger events
    CheckAddAt(entity, newPos);
    if (Remove(entity)) {
      Debug.Log($"Moving {entity} to {newPos}, Remove successful");
      entity.position = newPos;
      var add = Add(entity);
      Debug.Log($"Moving {entity} to {newPos}, Add successful: {add}");
    }
  }

  public bool Remove(T entity) {
    if (entities.Contains(entity)) {
      entity.grid = null;
      this[entity.position] = default;
      entities.Remove(entity);
      clusterCache = null;
      OnRemoved?.Invoke(entity);
      return true;
    }
    return false;
  }

  public IEnumerable<Vector2Int> Adjacent(Vector2Int pos) {
    foreach (var direction in FOUR_CONNECTED_WITH_SELF) {
      var newPos = pos + direction;
      if (InBounds(newPos)) {
        yield return newPos;
      }
    }
  }

  public IEnumerable<T> AdjacentEntities(Vector2Int pos) {
    // only 4 directions and self
    foreach (var direction in FOUR_CONNECTED_WITH_SELF) {
      var newPos = pos + direction;
      if (InBounds(newPos) && this[newPos] != null) {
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

  private List<Cluster> clusterCache;

  public List<Cluster> GetClusters() {
    if (clusterCache == null) {
      clusterCache = ComputeClusters();
    }
    return clusterCache;
  }

  private List<Cluster> ComputeClusters() {
    List<Cluster> clusters = new ();
    var spellEntities = entities.Where(e => e.spell != null).ToList();
    while (spellEntities.Count > 0) {
      var startEntity = spellEntities.First();
      var positions = BreadthFirstSearch(startEntity.position, (pos) => {
        var entity = this[pos];
        return entity != null && startEntity.spell == entity.spell;
      });
      Cluster cluster = new Cluster {
        grid = this,
        shape = positions.ToList(),
        spell = startEntity.spell,
        modifier = startEntity.modifier,
      };
      // remove cluster from spellEntities
      foreach (var pos in cluster.shape) {
        var entity = this[pos];
        spellEntities.Remove(entity);
      }
      clusters.Add(cluster);
    }
    return clusters;
  }

  public Cluster FindCluster(T entity) {
    return FindCluster(entity.position);
  }

  public Cluster FindCluster(Vector2Int pos) {
    return GetClusters().FirstOrDefault(c => c.shape.Contains(pos));
  }
}

public class Cluster : GridPositionsSpellContext {
  public List<Vector2Int> shape;
  public Spell spell;
  public SpellModifier modifier;

  public IEnumerable<Vector2Int> GetNeighbors() {
    return shape.SelectMany(pos => grid.Adjacent(pos)).Distinct().Except(shape);
  }

  public IEnumerable<Entity> GetNeighborsEntities() {
    return GetNeighbors().Select(pos => grid[pos]).Where(e => e != null);
  }

  public override IEnumerable<Vector2Int> GetPositions() {
    return GetNeighbors();
  }
}
