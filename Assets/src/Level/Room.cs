using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Random = UnityEngine.Random;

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
