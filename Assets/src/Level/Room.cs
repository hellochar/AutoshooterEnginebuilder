using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Random = UnityEngine.Random;
using QuikGraph;
using NaughtyAttributes;
using QuikGraph.Algorithms;

[Serializable]
public class RoomObject {
  public Vector2 position;
  public GameObject prefab;

  [SerializeReference]
  public Entity entity;
}

[Serializable]
public class Room {
  // bottom-left corner
  public Vector2Int position;
  // exclusive
  public Vector2Int size;

  public Vector2Int Center => position + size / 2;
  // exclusive
  public Vector2Int Max => position + size;
  public Vector2Int CenterLocal => size / 2;
  public RectInt bounds => new RectInt(position, size);

  public List<RoomObject> objects = new();

  [NonSerialized]
  public UndirectedGraph<Room, Edge<Room>> graph = new();

  public IEnumerable<Room> children => graph.Vertices;

  [ReadOnly]
  public List<Room> _inspectorChildren;

  [ReadOnly]
  public List<int> _inspectorConnections;

  public void PopulateInspectorValues() {
    _inspectorChildren = children.ToList();
    foreach (var child in children) {
      child._inspectorConnections = graph.AdjacentVertices(child).Select(otherRoom => _inspectorChildren.IndexOf(otherRoom)).ToList();
    }
  }

  public static Room CreateRoot(LevelGenerator levelGenerator) {
    return new Room {
      position = Vector2Int.zero,
      size = new Vector2Int(levelGenerator.terrain.width, levelGenerator.terrain.height)
    };
  }

  public Room Clamp(Vector2Int max) {
    // ensure size is within bounds
    size.x = Mathf.Clamp(size.x, 1, max.x - position.x - 1);
    size.y = Mathf.Clamp(size.y, 1, max.y - position.y - 1);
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

  public bool IsCorner(Vector2Int pos) {
    return pos == position || pos == position + new Vector2Int(size.x - 1, 0) || pos == position + new Vector2Int(0, size.y - 1) || pos == position + size - Vector2Int.one;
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

  public void PlaceRandomSubrooms(int numRooms, int minSize, int maxSize) {
    for (int i = 0; i < numRooms; i++) {
      bool overlap = false;
      Vector2Int position;
      Vector2Int size;
      int guard = 0;
      Room newRoom;
      do {
        overlap = false;
        size = new Vector2Int(Random.Range(minSize, maxSize), Random.Range(minSize, maxSize));
        position = new Vector2Int(Random.Range(1, Max.x - 1 - size.x), Random.Range(1, Max.y - 1 - size.y));
        newRoom = new Room { position = position, size = size };
        foreach (var room in children) {
          if (newRoom.Intersects(room)) {
            overlap = true;
            break;
          }
        }
      } while (overlap && (guard++) < 20);
      AddChild(newRoom);
    }
  }

  public void AddChild(Room room) {
    // TODO validate room is within bounds, and other validation
    graph.AddVertex(room);
  }

  public bool Intersects(Room room) {
    return bounds.Overlaps(room.bounds);
  }

  public bool Contains(Vector2Int pos) {
    return bounds.Contains(pos);
  }

  public IEnumerable<Vector2Int> BreadthFirstSearch(Vector2Int start, Func<Vector2Int, bool> predicate = null) {
    var visited = new HashSet<Vector2Int>();
    var queue = new Queue<Vector2Int>();
    queue.Enqueue(start);
    while (queue.Count > 0) {
      var pos = queue.Dequeue();
      if (visited.Contains(pos)) {
        continue;
      }
      visited.Add(pos);
      if (predicate?.Invoke(pos) ?? true) {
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
    var completeGraph = MakeCompleteGraph(children);
    var minimumSpanningTree = completeGraph.MinimumSpanningTreePrim((edge) => edge.Source.CentroidDistance(edge.Target));
    foreach (var edge in minimumSpanningTree) {
      Connect(edge.Source, edge.Target);
    }

    // An MST path is kind of fun but ultimately has lots of dead ends.
    // Experiment: detect leaf rooms and connect them to other terminal nodes (with a SECOND mst?!)

    // hmm, this can create "nonplanar" graphs (where the gizmo drawing shows the lines intersecting hard)
    // in general, routing a path is not guaranteed, if we're a dead-end and the other one is on the opposite end.
    var leaves = children.Where(room => graph.AdjacentDegree(room) == 1).ToList();
    var leavesGraph = MakeCompleteGraph(leaves);
    var leavesMST = leavesGraph.MinimumSpanningTreePrim((edge) => edge.Source.CentroidDistance(edge.Target));
    foreach (var edge in leavesMST) {
      Connect(edge.Source, edge.Target);
    }

    // Experiment - detect leaf rooms and connect them to the nearest other node that they're not already connected
    // to
    // Room leaf;
    // do {
    //   leaf = children.Where(room => graph.AdjacentDegree(room) == 1).PickRandom();
    //   if (leaf == null) {
    //     break;
    //   }
    //   var closest = children
    //     .Where(other => other != leaf && !graph.ContainsEdge(leaf, other))
    //     .OrderBy(other => CentroidDistance(other))
    //     .First();
    //   Connect(leaf, closest);
    // } while (leaf != null);

    // // But every room always having two paths is also a little boring, so disconnect *one* random edge
    // var randomEdge = graph.Edges.PickRandom();
    // graph.RemoveEdge(randomEdge);

    // ConnectChildrenClosest();
    // ConnectChildrenBasicCircuit();
  }

  private UndirectedGraph<Room, Edge<Room>> MakeCompleteGraph(IEnumerable<Room> rooms) {
    var completeGraph = new UndirectedGraph<Room, Edge<Room>>();
    completeGraph.AddVertexRange(rooms);
    foreach (var room in rooms) {
      foreach (var other in rooms) {
        if (room == other) {
          continue;
        }
        if (completeGraph.ContainsEdge(room, other)) {
          continue;
        }
        completeGraph.AddEdge(new Edge<Room>(room, other));
      }
    }
    return completeGraph;
  }

  public void ConnectChildrenClosest() {
    // connect rooms based on their distance
    foreach (var room in children) {
      var closest = children
        .Where(other => other != room && !graph.ContainsEdge(room, other))
        .OrderBy(other => CentroidDistance(other))
        .First();
      Connect(room, closest);
    }
  }

  public void Connect(Room child1, Room child2) {
    graph.AddEdge(new Edge<Room>(child1, child2));
  }

  public void ConnectChildrenBasicCircuit() {
    // draw a path between rooms
    for (int i = 0; i < children.Count() - 1; i++) {
      var room1 = children.ElementAt(i);
      var room2 = children.ElementAt(i + 1);
      Connect(room1, room2);
    }
    Connect(children.Last(), children.First());
  }

  public Vector2Int ClosestWithin(Vector2Int pos) {
    return new Vector2Int(
      Mathf.Clamp(pos.x, position.x, Max.x - 1),
      Mathf.Clamp(pos.y, position.y, Max.y - 1)
    );
  }

  public Vector2Int ClosestOnNoncornerPerimeter(Vector2Int pos) {
    var closest = ClosestWithin(pos);
    if (IsCorner(closest)) {
      // get the adjacent tiles that are within this Room (which we assume aren't corners since we assume size >= 3)
      // and pick a random one
      closest = GetAdjacent(closest).Where(Contains).PickRandom();
    }
    return closest;
  }

  public float CentroidDistance(Room other) {
    return Vector2.Distance(Center, other.Center);
  }

  public IEnumerable<Vector2Int> LinePath(Room other) {
    // draw a straight line between the closest points of the two rooms
    var myEndPoint = ClosestWithin(other.Center);
    var otherEndPoint = other.ClosestWithin(Center);
    return BresenhamLine(myEndPoint, otherEndPoint);
  }

  public static IEnumerable<Vector2Int> BresenhamLine(Vector2Int myEndPoint, Vector2Int otherEndPoint) {
    int x0 = myEndPoint.x;
    int y0 = myEndPoint.y;
    int x1 = otherEndPoint.x;
    int y1 = otherEndPoint.y;

    int dx = Mathf.Abs(x1 - x0);
    int dy = Mathf.Abs(y1 - y0);
    int sx = x0 < x1 ? 1 : -1;
    int sy = y0 < y1 ? 1 : -1;
    int err = dx - dy;

    while (true) {
      yield return new Vector2Int(x0, y0);

      if (x0 == x1 && y0 == y1) {
        break;
      }

      int e2 = 2 * err;
      if (e2 > -dy) {
        err -= dy;
        x0 += sx;
      }
      if (e2 < dx) {
        err += dx;
        y0 += sy;
      }
    }
  }
}
