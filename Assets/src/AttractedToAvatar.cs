using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttractedToAvatar : MonoBehaviour {
  private GameObject avatar;
  public float attractionForce = 10.0f;
  public float distanceThreshold = 2.0f;
  public float bobbleSpeed = 1.0f;
  public float bobbleHeight = 0.01f;
  void Start() {
    avatar = GameObject.Find("Avatar");
  }

  void Update() {
    if (avatar == null) {
      return;
    }
    Vector3 direction = avatar.transform.position - transform.position;
    float distance = direction.magnitude;
    if (distance < distanceThreshold) {
      // move towards avatar, going from 0 to 1 as distance goes from distanceThreshold to 0
      float t = Mathf.Max(1 - (distance / distanceThreshold), 0.2f);
      transform.position = Vector3.MoveTowards(transform.position, avatar.transform.position, t * attractionForce * Time.deltaTime);
    } else {
      // bobble up and down; technically this is imperfect integration and we should make the sprite bobble a separate gameobject
      transform.position += new Vector3(0, Mathf.Sin(2 * Mathf.PI * Time.unscaledTime * bobbleSpeed) * bobbleHeight, 0);
    }
  }
}
