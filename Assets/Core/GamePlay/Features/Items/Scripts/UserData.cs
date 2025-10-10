using System;
using UnityEngine.Serialization;

#pragma warning disable CS8601
[Serializable]
public class UserData
{
    public int[] Equipped;
    public int[] Purchased;
    public int BossProgressionLevel;
    public int ShipLevel = 1;
    public const int ShipMaxLevel = 5;
    public static int MaxEquippedItems = 2;

    public int coins;
    public static int hightScore;
 

    public static int coinsAllTime;
    public static int startingGold = coinsAllTime / 10;
}