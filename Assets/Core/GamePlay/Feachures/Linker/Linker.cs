global using static Linker; //во имя Глеба
using System;
using UnityEngine;
using UnityEngine.Serialization;

[DefaultExecutionOrder(-1000)]
public class Linker : MonoBehaviour
{
    public static GameBounds gameBounds;
    public static Joystick joystick;
    public static Transform player;
    public static Rigidbody2D playerRB;

    public static PlayerMovement playerMovement;
    public static Func<Vector3> nextSpawnPoint;
    public static EnemyCollection enemyCollection;

    public static ItemsInventory itemsInventory;
    public static UserData userData;

    public static PlayerShootingSystem playerShootingSystem;
    public static PlayerShootingRotator shootingRotator;

    public ItemsInventory ItemsInventory;
    public UserData UserData;

    private void Awake()
    {
        itemsInventory = ItemsInventory;
        userData = UserData;
    }

    private void OnDestroy()
    {
        // === Зануление всех статических полей ===
        gameBounds = null;
        joystick = null;
        player = null;
        playerRB = null;
        playerMovement = null;
        nextSpawnPoint = null; 
        enemyCollection = null;
        itemsInventory = null;
        userData = null;
        playerShootingSystem = null;
        // =======================================
    }
}