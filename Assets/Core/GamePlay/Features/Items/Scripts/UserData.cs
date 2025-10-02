using System;
using UnityEngine.Serialization;

#pragma warning disable CS8601
[Serializable]
public class UserData
{
    public int[] Equipped;
    public int BossProgressionLevel;
    public static int MaxEquippedItems = 5;

    public int coins;
    public int hightScore;
    public Action Updated;

    public int coinsAllTime;
    public int startingGold;
}