using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using QuikGraph;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Level))]
public partial class LevelGenerator : MonoBehaviour {
  public Level level;
  public LevelDescription description => level.description;
  public TerrainDescription terrain => description.terrain;
  public GameObject itemOnGround;
  public TileBase wall;
  public TileBase door;
  public TileBase grass;
  public TileBase brick;
  public TileBase flower;
  public GameObject downstairsPrefab;
  public GameObject coin, gem;
  public GameObject tilemapObject;
  public Tilemap tilemap => tilemapObject.GetComponent<Tilemap>();
  [NaughtyAttributes.ReadOnly, SerializeReference, SubclassSelector]
  public Room root;
  [NaughtyAttributes.ReadOnly]
  List<GameObject> spawnedObjects = new();

#if UNITY_EDITOR
  void OnDrawGizmos() {
    // draw room connections in root
    if (root != null) {
      foreach (var edge in root.graph.Edges) {
        Gizmos.color = Color.green;
        Vector3 from = new Vector3(edge.Source.Center.x, edge.Source.Center.y, 0);
        Vector3 to = new Vector3(edge.Target.Center.x, edge.Target.Center.y, 0);
        Gizmos.DrawLine(from, to);
      }
      root.PopulateInspectorValues();
    }
      // // Draw a small sphere at the position
      // Gizmos.DrawSphere(position, 0.5f);

      // // Draw the number as a label
      // UnityEditor.Handles.Label(position, label);
  }
#endif

  void Start() {
#if UNITY_EDITOR
    if (root == null) {
      Generate();
    }
#else
    Generate();
#endif
    // put player at start position
    PlayerController.instance.transform.position = new Vector3(playerSpawn.x, playerSpawn.y, 0);
  }

  [NaughtyAttributes.Button]
  public void Generate() {
    Clear();

    ProcgenTerrain();
  }

  [NaughtyAttributes.Button]
  public void Clear() {
    tilemap.ClearAllTiles();
    foreach (var obj in spawnedObjects) {
      DestroyImmediate(obj);
    }
    spawnedObjects.Clear();
    root = null;
    tiles = null;
    claims = null;
  }

  TileBase[,] tiles;
  Room[,] claims;
  public Vector2Int playerSpawn;
  void ProcgenTerrain() {
    tiles = new TileBase[terrain.width, terrain.height];
    claims = new Room[terrain.width, terrain.height];

    root = Room.CreateRoot(this);

    ProcgenRootRoom(root);

    SpawnObjects(root);

    ApplyToTilemap(tiles);
  }

  private void ProcgenRootRoom(Room root) {
    // Generate
    root.PlaceRandomSubrooms(terrain.numRooms, terrain.minRoomSize, terrain.maxRoomSize);
    root.ConnectChildren();

    // Draw
    Draw(root.GetPerimeter(), wall);

    var roomCandidates = new List<Room>(root.children);
    // randomly choose a room to be the spawn, and another to be the exit
    var spawnRoom = roomCandidates.PickRandom();
    roomCandidates.Remove(spawnRoom);
    var exitRoom = roomCandidates.PickRandom();
    roomCandidates.Remove(exitRoom);

    ProcgenSpawnRoom(spawnRoom);
    ProcgenExitRoom(exitRoom);

    foreach (var room in roomCandidates) {
      ProcgenSubroom(room);
    }
    int numRewards = Mathf.Min(terrain.numRewards, roomCandidates.Count);
    for (int i = 0; i < numRewards; i++) {
      var room = roomCandidates.PickRandom();
      roomCandidates.Remove(room);
      // put one entity in the center
      var entity = new Entity();
      if (Random.value < 0.5f) {
        entity.spell = description.spells.PickRandom();
      } else {
        entity.modifier = description.modifiers.PickRandom();
      }
      room.AddObject(new RoomObject { position = room.CenterLocal, entity = entity });
    }

    for (int i = 0; i < terrain.numGrassPatches; i++) {
      var start = root.RandomPositionInt();
      var patch = root.BreadthFirstSearch(start).Take(terrain.grassPatchSize);
      Draw(patch, grass);
    }

    // Draw paths
    foreach (var edge in root.graph.Edges) {
      FindAndDrawPath(edge.Source, edge.Target);
    }

    // Fill the space with coins
    // compute the poisson min distance based on the number of coins
    float minDist = Mathf.Sqrt(terrain.width * terrain.height / (terrain.numCoins + 1));

    Draw(root.RandomPositionsInt(25), flower);

    if (terrain.filled) {
      // fill null tiles with wall
      for (int x = 0; x < terrain.width; x++) {
        for (int y = 0; y < terrain.height; y++) {
          if (tiles[x, y] == null && claims[x, y] == null) {
            tiles[x, y] = wall;
          }
        }
      }
    }

    List<Vector2Int> freeTiles = root.GetInside().Where(pos => tiles[pos.x, pos.y] != wall).Shuffle().ToList();
    Vector2 half = new Vector2(0.5f, 0.5f);
    root.AddObjects(
      freeTiles.Take(terrain.numCoins).Select(pos => new RoomObject { position = pos + half, prefab = coin })
    );
    root.AddObjects(
      freeTiles.Skip(terrain.numCoins).Take(terrain.numGems).Select(pos => new RoomObject { position = pos + half, prefab = gem })
    );

    // root.AddObjects(
    //   root.PoissonDiscSamples(minDist, terrain.numCoins).Select(pos => new RoomObject { position = pos, prefab = coin })
    // // root.RandomPositions(terrain.numCoins, 0.5f).Select(pos => new RoomObject { position = pos, prefab = coin })
    // );

    // root.AddObjects(
    //   root.RandomPositions(terrain.numGems, 0.5f).Select(pos => new RoomObject { position = pos, prefab = gem })
    // );
  }

  public void FindAndDrawPath(Room room1, Room room2) {
    // extremely reasonable; a little boring
    var combinedCenter = (room1.Center + room2.Center) / 2;
    var pos1Safe = room1.ClosestOnNoncornerPerimeter(combinedCenter);
    var pos2Safe = room2.ClosestOnNoncornerPerimeter(combinedCenter);

    // creates weird curlicues
    // var pos1 = room1.ClosestWithin(room2.Center);
    // var pos2 = room2.ClosestWithin(room1.Center);

    // not too bad; can create these roundabout paths that hug the edge of the rooms and feels a bit convoluted
    var pos1RandomPerimeter = room1.GetDoorPos(0);
    var pos2RandomPerimeter = room2.GetDoorPos(1);

    var pos1 = Random.value < 0.5f ? pos1Safe : pos1RandomPerimeter;
    var pos2 = Random.value < 0.5f ? pos2Safe : pos2RandomPerimeter;

    var path = Pathfinding.FindPath(
      tiles,
      room1.GetEntrancePos(pos1),
      room2.GetEntrancePos(pos2),
      CostFnBrickPathfinding,
      (pos) => claims[pos.x, pos.y] == null
    );
    if (path != null) {
      Draw(path, brick);
    }
    Draw(pos1, door);
    Draw(pos2, door);
    // path.SelectMany(pos => Grid.FOUR_CONNECTED.Select(dir => pos + dir)).ToList().Where(pos => tiles[pos.x, pos.y] ForEach(pos => Draw(pos, null))
  }

  private void ProcgenSpawnRoom(Room room) {
    CarveRoom(room);
    // put player in the center
    playerSpawn = room.Center;
  }

  private void ProcgenExitRoom(Room room) {
    CarveRoom(room);
    // put exit in the center
    room.AddObject(new RoomObject { position = room.CenterLocal + Vector2.one / 2, prefab = downstairsPrefab });
  }

  private void ProcgenSubroom(Room room) {
    CarveRoom(room);
  }

  private void CarveRoom(Room room) {
    Draw(room.GetPerimeter(), wall);
    Draw(room.GetInside(), null);
    Claim(room);
  }

  private void Claim(Room room) {
    foreach (var pos in room.bounds.allPositionsWithin) {
      if (claims[pos.x, pos.y] != null) {
        Debug.LogError($"Overlapping claims at {pos}");
      }
      claims[pos.x, pos.y] = room;
    }
  }

  private void Draw(IEnumerable<Vector2Int> enumerable, TileBase tile) {
    foreach (var p in enumerable) {
      Draw(p, tile);
    }
  }

  private void Draw(Vector2Int pos, TileBase tile) {
    tiles[pos.x, pos.y] = tile;
  }

  public void SpawnObjects(Room room) {
    foreach (var obj in room.objects) {
      var pos = new Vector3(obj.position.x + room.position.x, obj.position.y + room.position.y, 0);
      if (obj.prefab != null) {
        spawnedObjects.Add(
          Instantiate(obj.prefab, pos, Quaternion.identity, transform)
        );
      } else if (obj.entity != null) {
        var item = Instantiate(itemOnGround, pos, Quaternion.identity, transform);
        item.GetComponent<AvatarPickup>().entity = obj.entity;
        spawnedObjects.Add(item);
      }
    }
    foreach (var child in room.children) {
      SpawnObjects(child);
    }
  }

  private int CostFnBrickPathfinding(Vector2Int pos) {
    var tile = tiles[pos.x, pos.y];
    if (tile == null) {
      return 100;
    }
    if (tile == brick) {
      // try to avoid doubling up the same path
      return 1000;
    }
    if (tile == wall) {
      return 100000;
    }
    // avoid trampling grass
    if (tile == grass) {
      return 500;
    }
    return 1;
  }


  public void ApplyToTilemap(TileBase[,] tiles) {
    tilemap.ClearAllTiles();
    tilemap.size = new Vector3Int(terrain.width, terrain.height, 0);
    Vector3Int[] positions = new Vector3Int[terrain.width * terrain.height];
    TileBase[] tileArray = new TileBase[terrain.width * terrain.height];
    for (int x = 0; x < terrain.width; x++) {
      for (int y = 0; y < terrain.height; y++) {
        positions[x + y * terrain.width] = new Vector3Int(x, y, 0);
        tileArray[x + y * terrain.width] = tiles[x, y];
      }
    }
    tilemap.SetTiles(positions, tileArray);
  }
}
