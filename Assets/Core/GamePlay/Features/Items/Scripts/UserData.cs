using System;
using UnityEngine.Serialization;

#pragma warning disable CS8601
[Serializable]
public class UserData
{
    public int[] Equipped;
    public static int BossProgressionLevel;
    public static int MaxEquippedItems = 5;

    public int coins;
    public static int hightScore;
    public Action Updated;
    public Action MoneyUpdated;

    public static int coinsAllTime;
    public static int startingGold = 200;
}