using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Scroll : MonoBehaviour {
  // TODO UI that handles drag and drop
  public List<Entity> initialEntities = new List<Entity>();
  public Grid grid;
  void Awake() {
    grid = new Grid(5, 7);
    grid.OnAdded += HandleEntityAdded;
    grid.OnRemoved += HandleEntityRemoved;

    foreach (var entity in initialEntities) {
      grid.Add(entity);
    }
  }

  Dictionary<Entity, SpellInstance> spellInstances = new Dictionary<Entity, SpellInstance>();
  private void HandleEntityAdded(Entity entity) {
    if (entity.spell != null) {
      var context = grid.MakeAdjacentEntitySpellContext(entity.position);
      spellInstances.Add(entity, this.AddComponent<SpellInstance>().Configure(context, entity.spell));
    }
  }

  private void HandleEntityRemoved(Entity entity) {
    if (spellInstances.TryGetValue(entity, out var instance)) {
      Destroy(instance);
      spellInstances.Remove(entity);
    }
  }

  public void AddEntity(Entity entity) {
    // TODO show add UI to let user pick a position
    bool added = false;
    while (!added) {
      Vector2Int position = new Vector2Int(UnityEngine.Random.Range(0, grid.width), UnityEngine.Random.Range(0, grid.height));
      entity.position = position;
      added = grid.Add(entity);
    }
  }
}
