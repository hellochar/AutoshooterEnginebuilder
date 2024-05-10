using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wiggle : SpellMonoBehaviour {
  // TODO scale with speed
  float frequency = 1.0f;
  float amplitude = 1.0f;

  void Start() {

  }

  // Update is called once per frame
  public override void Update() {
    // move the object sideways

    // f(x) = x / stats.duration * sin(2 * pi * frequency * x)
    // derivative of a * x * sin(b * x)
    // = a * (sin(b * x) + x * b * cos(b * x))
    // a * x goes from 0 to amplitude over x = 0 to stats.duration
    float x = timeAlive;
    float a = amplitude / stats.duration;
    float b = 2 * Mathf.PI * frequency;
    float derivative = a * (Mathf.Sin(b * x) + x * b * Mathf.Cos(b * x));
    // float magnitude = lerpedAmplitude * Mathf.Sin(2 * Mathf.PI * frequency * timeAlive);

    var velocity = transform.up * derivative;

    var offset = velocity * Time.deltaTime;

    // move in world space by displacement amount in the object's local Y axis
    transform.position += offset;
  }
}
