using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Scroll : MonoBehaviour {
  public static int WIDTH = 5;
  public static int HEIGHT = 7;
  // TODO UI that handles drag and drop
  public List<Entity> initialEntities = new List<Entity>();
  [NonSerialized]
  public Grid grid;
  void Awake() {
    grid = new Grid(WIDTH, HEIGHT);
    grid.OnAdded += HandleEntityAdded;
    grid.OnRemoved += HandleEntityRemoved;

    foreach (var entity in initialEntities) {
      grid.Add(entity);
    }

    CheckSyncClusters();
  }

  public List<Cluster> lastSyncedClusters;
  private void CheckSyncClusters() {
    var clusters = grid.GetClusters();
    if (lastSyncedClusters != clusters) {
      SyncClusters(clusters);
    }
  }

  Dictionary<Cluster, SpellInstance> spellClusterInstances = new ();
  private void SyncClusters(List<Cluster> clusters) {
    foreach (var cluster in clusters) {
      Debug.Log($"Cluster - shape: {cluster.shape}, spell: {cluster.spell}");
    }
    // foreach (var instance in spellClusterInstances.Values) {
    //   Destroy(instance);
    // }
    // spellClusterInstances.Clear();

    // foreach (var cluster in clusters) {
    //   var context = new ClusterAdjacentSpellContext { cluster = cluster, grid = grid };
    //   spellClusterInstances.Add(cluster, this.AddComponent<SpellInstance>().Configure(context, cluster.spell));
    // }
  }

  Dictionary<Entity, SpellInstance> spellInstances = new Dictionary<Entity, SpellInstance>();
  private void HandleEntityAdded(Entity entity) {
    if (entity.spell != null) {
      // var context = new EntityAdjacentSpellContext { grid = grid, entity = entity };
      var cluster = grid.FindCluster(entity.position);
      Debug.Log($"Cluster - shape: {cluster.shape}, spell: {cluster.spell}");
      spellInstances.Add(entity, this.AddComponent<SpellInstance>().Configure(cluster, entity.spell));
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
