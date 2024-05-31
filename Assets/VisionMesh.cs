using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class VisionMesh : MonoBehaviour {
  MeshFilter meshFilter;
  MeshRenderer meshRenderer;
  Rigidbody2D rb2D;
  BoxCollider2D myBounds;
  public Mesh mesh;

#if UNITY_EDITOR
  void OnValidate() {
    if (enabled && gameObject.activeInHierarchy) {
      UnityEditor.EditorApplication.delayCall += Setup;
    }
  }

  void OnDrawGizmos() {
    Setup();

    // Gizmos.color = Color.red;
    // foreach (var vertex in levelCorners) {
    //   Gizmos.DrawSphere(vertex, 0.1f);
    // }

    float size = 0.5f;
    float alpha = 0.8f;

    Gizmos.color = new Color(1, 0, 0, alpha);
    foreach (var vertex in relevantLevelCorners) {
      Gizmos.DrawSphere(vertex, size);
    }

    Gizmos.color = new Color(0, 1, 0, alpha);
    foreach (var vertex in contactPoints) {
      Gizmos.DrawSphere(vertex, size);
    }

    // draw bounds corners in yellow
    Gizmos.color = new Color(1, 1, 0, alpha);
    var bounds = myBounds.bounds;
    Gizmos.DrawSphere(bounds.min, size);
    Gizmos.DrawSphere(new Vector2(bounds.min.x, bounds.max.y), 0.5f);
    Gizmos.DrawSphere(bounds.max, size);
    Gizmos.DrawSphere(new Vector2(bounds.max.x, bounds.min.y), 0.5f);

    for (int i = 0; i < raycastPoints.Count; i++) {
      var vertex = raycastPoints[i];
      // Gizmos.color = new Color(0, 1, 1, 0.5f);
      // Gizmos.DrawSphere(vertex, 0.5f);
      // draw the index
      UnityEditor.Handles.Label(vertex, i.ToString());
    }
  }
#endif


  [ContextMenu("Reset")]
  void Reset() {
    mesh = null;
    colliderMesh = null;
    allLevelCorners = null;
  }

  [ContextMenu("Setup")]
  private void Setup() {
    meshFilter = GetComponent<MeshFilter>();
    meshRenderer = GetComponent<MeshRenderer>();
    rb2D = GetComponent<Rigidbody2D>();
    myBounds = GetComponent<BoxCollider2D>();
    if (mesh == null) {
      mesh = new Mesh();
    }
    mesh.name = "VisionMesh";
    meshFilter.mesh = mesh;

    if (colliderMesh == null) {
      colliderMesh = collider.CreateMesh(true, true);
      allLevelCorners = colliderMesh.vertices;
    }
    // ComputeFieldOfViewColliderMeshBased();
    // ComputeFieldOfViewRaytraceSampleBased();
    ComputeFieldOfViewCornersBased();
    mesh.RecalculateNormals();
  }

  public new CompositeCollider2D collider;
  public float distance;
  public LayerMask layerMask = -1;
  public int numSamples;

  [ReadOnly, BoxGroup("Debug")]
  public Mesh colliderMesh;

  [ReadOnly, BoxGroup("Debug/Raycast Points")]
  public Vector3[] allLevelCorners;

  [ReadOnly, BoxGroup("Debug/Raycast Points")]
  public List<Vector2> relevantLevelCorners;

  [ReadOnly, BoxGroup("Debug/Raycast Points")]
  public List<Vector2> contactPoints = new ();

  [ReadOnly, BoxGroup("Debug/Raycast Points")]
  public List<Vector2> raycastPoints = new ();

  ContactPoint2D[] contacts = new ContactPoint2D[32];
  private void ComputeFieldOfViewCornersBased() {
    mesh.Clear();

    Vector2 center = transform.position;

    // Find all level corner vertices within my distance
    // Add in the contacts of my rigidbody that collide with the map
    // And add in the four corners of my bounding box (for a square vision field,
    // which we're using instead of a circle because we can hide the corners
    // outside the camera view anyways)
    //
    // Sort them by angle

    // for each one, raycast, then create a triangle fan

    var bounds = myBounds.bounds;

    raycastPoints.Clear();

    relevantLevelCorners = allLevelCorners.Where(v => bounds.Contains(v)).Select(v => (Vector2) v).ToList();
    raycastPoints.AddRange(relevantLevelCorners);

    ContactFilter2D filter = new ContactFilter2D {
      layerMask = layerMask,
      useLayerMask = true
    };
    int numContacts = rb2D.GetContacts(filter, contacts);
    contactPoints = contacts.Take(numContacts).Select(c => c.point).ToList();
    raycastPoints.AddRange(contactPoints);

    raycastPoints.Add(bounds.min);
    raycastPoints.Add(new Vector2(bounds.min.x, bounds.max.y));
    raycastPoints.Add(bounds.max);
    raycastPoints.Add(new Vector2(bounds.max.x, bounds.min.y));

    // sort them by angle
    raycastPoints.Sort((a, b) => {
      var angleA = Mathf.Atan2(a.y - center.y, a.x - center.x);
      var angleB = Mathf.Atan2(b.y - center.y, b.x - center.x);
      return angleA.CompareTo(angleB);
    });

    Vector3[] vertices = new Vector3[raycastPoints.Count + 1];

    // vertices are positioned relative to transform.position
    vertices[0] = Vector3.zero;

    for (int i = 0; i < raycastPoints.Count; i++) {
      Vector2 offset = raycastPoints[i] - center;
      var distance = myBounds.bounds.size.magnitude / 2;
      int hitCount = Physics2D.RaycastNonAlloc(center, offset, _hits, distance, layerMask);
      if (hitCount > 0) {
        RaycastHit2D hit = _hits[0];
        vertices[i + 1] = hit.point - center;
      } else {
        vertices[i + 1] = offset;
      }
    }

    mesh.vertices = vertices;

    // Fan out from the center point to each point around the vision cone.
    List<int> triangles = new List<int>();
    for (int i = 1; i < mesh.vertexCount; i++) {
      triangles.Add(0);
      triangles.Add(i);
      var indexLastPoint = i + 1;
      if (indexLastPoint >= mesh.vertexCount) {
        indexLastPoint = 1;
      }
      triangles.Add(indexLastPoint);
    }
    mesh.triangles = triangles.ToArray();
  }

  private void ComputeFieldOfViewRaytraceSampleBased() {
    mesh.Clear();

    // spread numSamples raycasts evenly around the circle centered around me, and add their collision the mesh
    Vector2 center = transform.position;
    Vector3[] vertices = new Vector3[numSamples + 1];

    // vertices are positioned relative to transform.position
    vertices[0] = Vector3.zero;

    for (int i = 0; i < numSamples; i++) {
      float angle = i * Mathf.PI * 2 / numSamples;
      Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
      int hitCount = Physics2D.RaycastNonAlloc(center, direction, _hits, distance, layerMask);
      if (hitCount > 0) {
        RaycastHit2D hit = _hits[0];
        vertices[i + 1] = hit.point - center;
      } else {
        vertices[i + 1] = direction * distance;
      }
    }

    mesh.vertices = vertices;

    // Fan out from the center point to each point around the vision cone.
    List<int> triangles = new List<int>();
    for (int i = 1; i < mesh.vertexCount; i++) {
      triangles.Add(0);
      triangles.Add(i);
      var indexLastPoint = i + 1;
      if (indexLastPoint >= mesh.vertexCount) {
        indexLastPoint = 1;
      }
      triangles.Add(indexLastPoint);
    }
    mesh.triangles = triangles.ToArray();
  }

  private void ComputeFieldOfViewColliderMeshBased() {
    mesh.Clear();
    // CompositeCollider2D compositeCollider = collider as CompositeCollider2D;

    // TilemapCollider2D tilemapCollider = collider as TilemapCollider2D;
    // 1. Get the points that define the object's collider, or otherwise find the edges of the collider.
    var center = transform.position;
    Vector3[] colliderPoints = colliderMesh.vertices;

    Array.Sort(colliderPoints, (a, b) => {
      var angleA = Mathf.Atan2(a.y - center.y, a.x - center.x);
      var angleB = Mathf.Atan2(b.y - center.y, b.x - center.x);
      return angleA.CompareTo(angleB);
    });

    // 2. For each point,
    List<Vector3> boundaryPoints = new List<Vector3>();
    for (int i = 0; i < colliderPoints.Length; i++) {
      Vector2 point = colliderPoints[i];
      Vector2 direction = (point - (Vector2)transform.position).normalized;

      // Cast a ray from your vision cone source through the point to the edge of your vision cone.
      RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, layerMask);

      if (hit.collider == null) {
        // we didn't hit anything - put an endpoint at the edge of the vision cone
        boundaryPoints.Add(point + direction * distance);
      } else {
        // Wherever the ray hits, add that point to your mesh.
        boundaryPoints.Add(hit.point);

        // then, if we're on a corner, do a RaycastPastCorner to get the point behind it
        RaycastHit2D hitPastCorner = RaycastPastCorner(hit.point, point);

        // Add the point behind the corner to your mesh.
        if (hitPastCorner.collider != null) {
          boundaryPoints.Add(hitPastCorner.point);
        }
      }
    }

    mesh.vertices = new Vector3[]{ transform.position }.Concat(boundaryPoints).ToArray();

    // 3. Finally, complete the mesh, fanning out from the center point to each point around the vision cone.
    List<int> triangles = new List<int>();
    for (int i = 0; i < boundaryPoints.Count; i++) {
      triangles.Add(0);
      triangles.Add(i + 1);
      var indexLastPoint = i + 2;
      if (indexLastPoint >= boundaryPoints.Count) {
        indexLastPoint = 1;
      }
      triangles.Add(indexLastPoint);
    }
    mesh.triangles = triangles.ToArray();
  }

  // Make this conservatively large so you don't overflow it.
  RaycastHit2D[] _hits = new RaycastHit2D[10];

  RaycastHit2D RaycastPastCorner(Vector2 origin, Vector2 direction) {
    int hitCount = Physics2D.RaycastNonAlloc(
                      origin,
                      direction,
                      _hits,
                      distance,
                      layerMask);

    // If we hit nothing past the corner, return a miss.
    if (hitCount < 2)
      return default(RaycastHit2D);

    // Otherwise, return the first hit past the corner.
    // (If needed, you can inspect these hits and skip forward by some tolerance)
    return _hits[1];
  }


  void Awake() {
    Setup();
  }

  void Start() {
  }

  // Update is called once per frame
  void Update() {

  }
}
