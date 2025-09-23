global using static Linker;//во имя Глеба
using System;
using UnityEngine;

public class Linker : MonoBehaviour
{
    public static GameBounds gameBounds;
    public static Joystick joystick;
    public static Transform player;
    public new static Camera camera;
    public static PlayerMovement playerMovement;
    public static Func<Vector3> nextSpawnPoint;
    public static EnemyCollection enemyCollection;
}