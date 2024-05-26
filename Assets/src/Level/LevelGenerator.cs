using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using QuikGraph;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Level))]
public class LevelGenerator : MonoBehaviour {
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
  [NaughtyAttributes.ReadOnly]
  public Room root;
  [NaughtyAttributes.ReadOnly]
  List<GameObject> spawnedObjects = new();

#if UNITY_EDITOR
  void OnDrawGizmos() {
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
    Draw(root.GetPerimeter(), wall);
    if (terrain.filled) {
      Draw(root.GetInside(), wall);
    }

    root.PlaceRandomSubrooms(terrain.numRooms);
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

    for (int i = 0; i < terrain.numGrassPatches; i++) {
      var start = root.RandomPositionInt();
      var patch = root.BreadthFirstSearch(start, pos => tiles[pos.x, pos.y] == null).Take(terrain.grassPatchSize);
      Draw(patch, grass);
    }

    root.ConnectChildren();

    // we want to generally fill the space with coins
    // compute the poisson min distance based on the number of coins
    float minDist = Mathf.Sqrt(terrain.width * terrain.height / (terrain.numCoins + 1));

    root.AddObjects(
      root.PoissonDiscSamples(minDist, terrain.numCoins).Select(pos => new RoomObject { position = pos, prefab = coin })
    // root.RandomPositions(terrain.numCoins, 0.5f).Select(pos => new RoomObject { position = pos, prefab = coin })
    );

    root.AddObjects(
      root.RandomPositions(terrain.numGems, 0.5f).Select(pos => new RoomObject { position = pos, prefab = gem })
    );

    Draw(root.RandomPositionsInt(25), flower);

    // add downstairs
    // root.AddObject(new RoomObject { position = root.Center, prefab = downstairsPrefab });
    root.AddObject(new RoomObject { position = root.Max - Vector2Int.one * 2, prefab = downstairsPrefab });
  }

  public void ConnectRooms(Room room1, Room room2) {
    var pos1 = room1.GetDoorPos(0);
    var pos2 = room2.GetDoorPos(1);
    var path = Pathfinding.FindPath(tiles, room1.GetEntrancePos(pos1), room2.GetEntrancePos(pos2), CostFnBrickPathfinding, (pos) => claims[pos.x, pos.y] == null);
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
    room.AddObject(new RoomObject { position = room.CenterLocal, prefab = downstairsPrefab });
  }

  private void ProcgenSubroom(Room room) {
    CarveRoom(room);
    // put one entity in the center
    var entity = new Entity();
    if (Random.value < 0.5f) {
      entity.spell = description.spells.PickRandom();
    } else {
      entity.modifier = description.modifiers.PickRandom();
    }
    room.AddObject(new RoomObject { position = room.CenterLocal, entity = entity });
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
      return 1;
    }
    if (tile == brick) {
      return 0;
    }
    if (tile == wall) {
      return 1000;
    }
    // avoid trampling grass
    if (tile == grass) {
      return 5;
    }
    return 1;
  }


  [Serializable]
  public class RoomObject {
    public Vector2 position;
    public GameObject prefab;

    [SerializeReference]
    public Entity entity;
  }

  [Serializable]
  public class Room {
    [SerializeReference]
    public LevelGenerator generator;

    public TerrainDescription terrain => generator.terrain;

    // bottom-left corner
    public Vector2Int position;
    public Vector2Int size;

    public Vector2Int Center => position + size / 2;
    public Vector2Int Max => position + size;
    public Vector2Int CenterLocal => size / 2;
    public RectInt bounds => new RectInt(position, size);

    public List<Room> children = new();

    public List<RoomObject> objects = new();

    public static Room CreateRoot(LevelGenerator levelGenerator) {
      return new Room {
        generator = levelGenerator,
        position = Vector2Int.zero,
        size = new Vector2Int(levelGenerator.terrain.width, levelGenerator.terrain.height)
      };
    }

    public Room Clamp() {
      // ensure size is within bounds
      size.x = Mathf.Clamp(size.x, 1, generator.terrain.width - position.x - 1);
      size.y = Mathf.Clamp(size.y, 1, generator.terrain.height - position.y - 1);
      return this;
    }

    public IEnumerable<Vector2Int> GetPerimeter() {
      for (int x = position.x; x < position.x + size.x; x++) {
        yield return new Vector2Int(x, position.y);
        yield return new Vector2Int(x, position.y + size.y - 1);
      }
      for (int y = position.y + 1; y < position.y + size.y - 1; y++) {
        yield return new Vector2Int(position.x, y);
        yield return new Vector2Int(position.x + size.x - 1, y);
      }
    }

    public IEnumerable<Vector2Int> GetCorners() {
      yield return position;
      yield return position + new Vector2Int(size.x - 1, 0);
      yield return position + new Vector2Int(0, size.y - 1);
      yield return position + size - Vector2Int.one;
    }

    public IEnumerable<Vector2Int> GetInside() {
      for (int x = position.x + 1; x < position.x + size.x - 1; x++) {
        for (int y = position.y + 1; y < position.y + size.y - 1; y++) {
          yield return new Vector2Int(x, y);
        }
      }
    }

    public Vector2Int?[] doors = new Vector2Int?[4];
    public Vector2Int GetDoorPos(int index) {
      if (doors[index] == null) {
        var otherDoors = doors.Where(d => d != null).ToList();
        // random point in perimeter that's not a corner
        doors[index] = GetPerimeter()
          .Except(GetCorners())
          .Except(otherDoors.SelectMany(pos => GetAdjacent(pos.Value)))
          .PickRandom();
        Debug.Log($"Perimeter: {string.Join(", ", GetPerimeter())}, Corners: {string.Join(", ", GetCorners())}, Other doors: {string.Join(", ", otherDoors)}, Door: {doors[index]}");
      }
      return doors[index].Value;
    }

    private IEnumerable<Vector2Int> GetAdjacent(Vector2Int pos) {
      return Directions.FOUR_CONNECTED.Select(dir => pos + dir);
    }

    public Vector2Int GetEntrancePos(Vector2Int perimeter) {
      // find the adjacent tile that's not in the room
      foreach (var dir in Directions.FOUR_CONNECTED) {
        var pos = perimeter + dir;
        if (!bounds.Contains(pos)) {
          return pos;
        }
      }
      return perimeter;
    }

    public Room Inset(int amount) {
      return new Room {
        generator = generator,
        position = position + new Vector2Int(amount, amount),
        size = size - new Vector2Int(amount * 2, amount * 2)
      };
    }

    public Vector2Int RandomPositionInt() {
      return new Vector2Int(Random.Range(position.x, Max.x), Random.Range(position.y, Max.y));
    }

    public IEnumerable<Vector2Int> RandomPositionsInt(int v) {
      return Enumerable.Range(0, v).Select(_ => RandomPositionInt());
    }

    public Vector2 RandomPosition(float inset = 0.0f) {
      return new Vector2(Random.Range(position.x + inset, Max.x - inset), Random.Range(position.y + inset, Max.y - inset));
    }

    public IEnumerable<Vector2> RandomPositions(int num, float inset = 0.0f) {
      return Enumerable.Range(0, num).Select(_ => RandomPosition(inset));
    }

    public IEnumerable<Vector2> PoissonDiscSamples(float minDist, int numSamples) {
      return PoissonDiscSampling.Generate(minDist, new Vector2(position.x, position.y), new Vector2(size.x, size.y), numSamples);
    }

    public void PutEntitiesOnGround(List<Entity> entities, int num) {
      // var modifierPool = new List<SpellModifier>(modifiers);
      for (int i = 0; i < num; i++) {
        // if (modifierPool.Count == 0) {
        //   break;
        // }
        var entity = entities[Random.Range(0, entities.Count)];
        // modifierPool.Remove(modifier);

        var pos = RandomPositionInt();

        objects.Add(new RoomObject { position = pos, entity = entity });
      }
    }

    internal void AddObject(RoomObject roomObject) {
      objects.Add(roomObject);
    }

    internal void AddObjects(IEnumerable<RoomObject> roomObjects) {
      objects.AddRange(roomObjects);
    }

    public void PlaceRandomSubrooms(int numRooms) {
      int minSize = generator.terrain.minRoomSize;
      int maxSize = generator.terrain.maxRoomSize;
      for (int i = 0; i < numRooms; i++) {
        bool overlap = false;
        Vector2Int position;
        Vector2Int size;
        int guard = 0;
        do {
          overlap = false;
          position = new Vector2Int(Random.Range(1, terrain.width - 1 - minSize), Random.Range(1, terrain.height - 1 - minSize));
          size = new Vector2Int(Random.Range(minSize, maxSize), Random.Range(minSize, maxSize));
          var newRoom = new Room { generator = generator, position = position, size = size }.Clamp();
          foreach (var room in children) {
            if (newRoom.Intersects(room)) {
              overlap = true;
              break;
            }
          }
        } while (overlap && (guard++) < 20);
        children.Add(new Room { generator = generator, position = position, size = size }.Clamp());
      }
    }

    public bool Intersects(Room room) {
      return bounds.Overlaps(room.bounds);
    }

    public bool Contains(Vector2Int pos) {
      return bounds.Contains(pos);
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
          foreach (var direction in Directions.GetRandomFourConnected()) {
            var newPos = pos + direction;
            if (bounds.Contains(newPos)) {
              queue.Enqueue(newPos);
            }
          }
        }
      }
    }

    public void ConnectChildren() {
      // draw a path between rooms
      for (int i = 0; i < children.Count - 1; i++) {
        var room1 = children[i];
        var room2 = children[i + 1];
        generator.ConnectRooms(room1, room2);
      }
      generator.ConnectRooms(children.Last(), children.First());
    }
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
