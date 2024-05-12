using System;
using System.Collections;
using System.Collections.Generic;
using IngameDebugConsole;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour {
  public static PlayerController instance;
  // per second
  public float baseSpeed = 1.0f;
  public float HP = 100;
  public int Score = 0;
  public int XP = 0;
  public int Ink = 0;
  public bool isDead => HP <= 0;

  // TODO scale xp per level
  public int Level0 => Mathf.FloorToInt(XP / 200);
  public int Level1 => Level0 + 1;
  public int XPInLevel => XP - Level0 * 200;
  public float XPPercent => XPInLevel / 200.0f;

  public float Mana = 100, MaxMana = 100;
  public float ManaRegen = 10;

  void Awake() {
    instance = this;
  }

  void Start() {
    DebugLogConsole.AddCommandInstance("SetHP", "Set the player's HP", "SetHP", this);
    DebugLogConsole.AddCommandInstance("SetSpeed", "Set the player's speed", "SetSpeed", this);
    DebugLogConsole.AddCommandInstance("SetSize", "Set the player's size", "SetSize", this);
    DebugLogConsole.AddCommandInstance("ZoomCamera", "Zoom the camera", "ZoomCamera", this);
  }

  private void SetHP(float HP) {
    this.HP = HP;
  }

  private void SetSpeed(float speed) {
    baseSpeed = speed;
  }

  private void SetSize(float size) {
    transform.localScale = new Vector3(size, size, 1);
  }

  private void ZoomCamera(float size) {
    Camera.main.orthographicSize = size;
    Camera.main.GetComponent<CameraController>().initialOffset = new Vector3(0, -size / 3, -10);
  }

  internal void Damage(Enemy enemy) {
    HP -= enemy.damage;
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
    PauseGameIfConsoleOpen();
    if (isDead) {
      GetComponentInChildren<SpriteRenderer>().color = new Color(1, 0, 0, 1.0f);
      return;
    }
    RegenMana();
    Move();
    UpdateHUD();
  }

  private void RegenMana() {
    Mana = Mathf.Clamp(Mana + ManaRegen * Time.deltaTime, 0, MaxMana);
  }

  private void UpdateHUD() {
    var HUDText = GameObject.Find("HUDText").GetComponent<TMPro.TMP_Text>();

    var level = GameObject.Find("Level").GetComponent<Level>();
    var elapsed = level.elapsed;
    // convert to mm:ss
    var format = TimeSpan.FromSeconds(elapsed).ToString(@"mm\:ss");
    HUDText.text = $"{format}\nHP: {HP}/100\nXP: {XP}\t\tInk: {Ink}\t\tScore: {Score}";
  }

  private void Move() {
    // move around
    // var horizontal = Input.GetAxis("Horizontal");
    // var vertical = Input.GetAxis("Vertical");
    // var input = moveAction.action.ReadValue<Vector2>();
    // Debug.Log($"Move: {input}");
    var velocity = lastMoveInput * baseSpeed;

    var offset = velocity * Time.deltaTime;
    transform.position += new Vector3(offset.x, offset.y, 0);

  }

  private void PauseGameIfConsoleOpen() {
    // detect if console is open
    DebugLogManager debugLogManager = FindObjectOfType<DebugLogManager>();
    // debugLogManager.IsLogWindowVisible
    if (debugLogManager.IsLogWindowVisible) {
      Time.timeScale = 0;
    } else {
      Time.timeScale = 1;
    }
  }

  public bool TryCast(SpellInstance instance) {
    var manaCost = instance.stats.manaCost;
    if (Mana >= manaCost) {
      Mana -= manaCost;
      return true;
    }

    return false;
  }
}
