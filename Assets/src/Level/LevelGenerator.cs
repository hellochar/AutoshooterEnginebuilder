using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Level))]
public class LevelGenerator : MonoBehaviour {
  public Level level;
  public LevelDescription description => level.description;
  public TerrainDescription terrain => description.terrain;
  public GameObject itemOnGround;
  public TileBase wall;
  public TileBase door;
  public GameObject downstairsPrefab;
  public GameObject tilemapObject;
  public Tilemap tilemap => tilemapObject.GetComponent<Tilemap>();
  [NaughtyAttributes.ReadOnly]
  public Room root;
  [NaughtyAttributes.ReadOnly]
  List<GameObject> spawnedObjects = new ();

  void Start() {
    #if UNITY_EDITOR
    if (root == null) {
      Generate();
    }
    #else
    Generate();
    #endif
    // put player at start position
    var startPos = new Vector3(2, 2, 0);
    PlayerController.instance.transform.position = startPos;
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
  }

  TileBase[,] tiles;
  void ProcgenTerrain() {
    tiles = new TileBase[terrain.width, terrain.height];

    root = Room.CreateRoot(this);

    ProcgenRootRoom(root);

    SpawnObjects(root);

    ApplyToTilemap(tiles);
  }

  private void ProcgenRootRoom(Room root) {
    Draw(root.GetPerimeter(), wall);

    root.PlaceRandomSubrooms(terrain.numRooms);
    foreach (var room in root.children) {
      ProcgenSubroom(room);
    }

    // add downstairs
    // root.AddObject(new RoomObject { position = root.Center, prefab = downstairsPrefab });
    root.AddObject(new RoomObject { position = root.Max - Vector2Int.one * 2, prefab = downstairsPrefab });
  }

  private void ProcgenSubroom(Room room) {
    Draw(room.GetPerimeter(), wall);
    Draw(room.GetDoorPos(), door);
    // put one entity in the center
    var entity = new Entity();
    if (Random.value < 0.5f) {
      entity.spell = description.spells.PickRandom();
    } else {
      entity.modifier = description.modifiers.PickRandom();
    }
    room.AddObject(new RoomObject { position = room.CenterLocal, entity = entity });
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
      var pos = new Vector3Int(obj.position.x + room.position.x, obj.position.y + room.position.y, 0);
      if (obj.prefab != null) {
        spawnedObjects.Add(
          Instantiate(obj.prefab, pos, Quaternion.identity, transform)
        );
      }
      else if (obj.entity != null || obj.Ink > 0) {
        var item = Instantiate(itemOnGround, pos, Quaternion.identity, transform);
        item.GetComponent<AvatarPickup>().entity = obj.entity;
        item.GetComponent<AvatarPickup>().InkRange = new Vector2(obj.Ink, obj.Ink);
        spawnedObjects.Add(item);
      }
    }
    foreach (var child in room.children) {
      SpawnObjects(child);
    }
  }



  [Serializable]
  public class RoomObject {
    public Vector2Int position;
    public GameObject prefab;

    [SerializeReference]
    public Entity entity;
    public int Ink;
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

    public List<Room> children = new ();

    public List<RoomObject> objects = new ();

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

    public Vector2Int GetDoorPos() {
      // random point in perimeter that's not a corner
      var perimeter = GetPerimeter().Except(GetCorners()).ToArray();
      return perimeter[Random.Range(0, perimeter.Length)];
    }

    public Room Inset(int amount) {
      return new Room {
        generator = generator,
        position = position + new Vector2Int(amount, amount),
        size = size - new Vector2Int(amount * 2, amount * 2)
      };
    }

    public Vector2Int RandomPosition() {
      return new Vector2Int(Random.Range(position.x, Max.x), Random.Range(position.y, Max.y));
    }

    public void PutEntitiesOnGround(List<Entity> entities, int num) {
      // var modifierPool = new List<SpellModifier>(modifiers);
      for (int i = 0; i < num; i++) {
        // if (modifierPool.Count == 0) {
        //   break;
        // }
        var entity = entities[Random.Range(0, entities.Count)];
        // modifierPool.Remove(modifier);

        var pos = RandomPosition();

        objects.Add(new RoomObject { position = pos, entity = entity });
      }
    }

    internal void AddObject(RoomObject roomObject) {
      objects.Add(roomObject);
    }

    public void PlaceRandomSubrooms(int numRooms) {
      int minSize = generator.terrain.minRoomSize;
      int maxSize = generator.terrain.maxRoomSize;
      for (int i = 0; i < numRooms; i++) {
      bool overlap = false;
      Vector2Int position;
      Vector2Int size;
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
      } while (overlap);
      children.Add(new Room { generator = generator, position = position, size = size }.Clamp());
      }
    }

    private bool Intersects(Room room) {
      return bounds.Overlaps(room.bounds);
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
