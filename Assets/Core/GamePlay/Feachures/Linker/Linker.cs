global using static Linker; //во имя Глеба
using System;
using UnityEngine;
using UnityEngine.Serialization;

public class Linker : MonoBehaviour
{
    public static CoinsCounter coinsCounter;
    public static GameBounds gameBounds;
    public static Joystick joystick;
    public static Transform player;

    public static PlayerMovement playerMovement;
    public static Func<Vector3> nextSpawnPoint;
    public static EnemyCollection enemyCollection;

    public static ItemsInventory itemsInventory;
    public static UserData userData;

    [FormerlySerializedAs("ShopInventory")] public ItemsInventory _itemsInventory;
    public UserData UserData;

    private void Awake()
    {
        itemsInventory = _itemsInventory;
        userData = UserData;
    }
}