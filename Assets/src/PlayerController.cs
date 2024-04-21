using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour {
  // per second
  public float baseSpeed = 1.0f;
  public float HP = 100;
  public int Score = 0;

  // public InputActionReference moveAction;

  internal void Damage(Enemy enemy) {
    HP -= enemy.damage;
  }

  void Start() {

  }

  private Vector2 lastMoveInput = Vector2.zero;
  void OnMove(InputValue value) {
    lastMoveInput = value.Get<Vector2>();
    // Debug.Log($"Move: {lastMoveInput}");

    // var inputRaw = new Vector2(horizontal, vertical);
    // var rawMagnitude = inputRaw.magnitude;
    // var clampedMagnitude = rawMagnitude > 1 ? 1 : rawMagnitude;
    // var inputNormalized = inputRaw.normalized * clampedMagnitude;

    // var velocity = inputNormalized * baseSpeed;

    // var velocity = input * baseSpeed;

    // var offset = velocity * Time.deltaTime;
    // transform.position += new Vector3(offset.x, offset.y, 0);

  }

  // Update is called once per frame
  void Update() {
    // move around
    // var horizontal = Input.GetAxis("Horizontal");
    // var vertical = Input.GetAxis("Vertical");
    // var input = moveAction.action.ReadValue<Vector2>();
    // Debug.Log($"Move: {input}");
    var velocity = lastMoveInput * baseSpeed;

    var offset = velocity * Time.deltaTime;
    transform.position += new Vector3(offset.x, offset.y, 0);

    var HUDText = GameObject.Find("HUDText").GetComponent<TMPro.TMP_Text>();

    var level = GameObject.Find("Level").GetComponent<Level>();
    var elapsed = level.elapsed;
    // convert to mm:ss
    var format = TimeSpan.FromSeconds(elapsed).ToString(@"mm\:ss");
    HUDText.text = $"{format}\nHP: {HP}\nScore: {Score}";
  }
}
