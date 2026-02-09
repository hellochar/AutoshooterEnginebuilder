using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public interface ISpellContext {
  SpellModifierList Modifiers { get; }
}

public class EmptyContext : ISpellContext {
  public static EmptyContext Instance = new EmptyContext();
  public SpellModifierList Modifiers => new SpellModifierList();
  private EmptyContext() { }
}

public abstract class GridPositionsSpellContext : ISpellContext {
  public Grid grid;

  public abstract IEnumerable<Vector2Int> GetPositions();
  public SpellModifierList Modifiers {
    get {
      var modifiers = new SpellModifierList();
      foreach (var pos in GetPositions()) {
        if (grid.InBounds(pos) && grid[pos]?.modifier != null) {
          modifiers.Add(grid[pos].modifier);
        }
      }
      return modifiers;
    }
  }
}

public class EntityAdjacentSpellContext : GridPositionsSpellContext {
  public Entity entity;

  public override IEnumerable<Vector2Int> GetPositions() {
    return grid.Adjacent(entity.position);
  }
}

public class ClusterAdjacentSpellContext : GridPositionsSpellContext {
  public Cluster cluster;
  public override IEnumerable<Vector2Int> GetPositions() {
    return cluster.GetNeighbors();
  }
}
