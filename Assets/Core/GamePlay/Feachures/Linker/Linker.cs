global using static Linker; //во имя Глеба
using System;
using UnityEngine;

public class Linker : MonoBehaviour
{
    public static CoinsCounter coinsCounter;
    public static GameBounds gameBounds;
    public static Joystick joystick;
    public static Transform player;

    public static PlayerMovement playerMovement;
    public static Func<Vector3> nextSpawnPoint;
    public static EnemyCollection enemyCollection;

    public static ShopInventory shopInventory;
    public static UserData userData;

    public ShopInventory ShopInventory;
    public UserData UserData;

    private void Awake()
    {
        shopInventory = ShopInventory;
        userData = UserData;
    }
}