using System;
using System.Linq;

#pragma warning disable CS8601
[Serializable]
public class UserData
{
    public int[] Equipped;
    public int[] Purchased;
    public int BossProgressionLevel;
    public int ShipLevel = 1; //from 1 to 5
    public const int ShipMaxLevel = 5;

    public int coins;
    public static int hightScore;
    public static int coinsAllTime;
    public static int runsCompleted;
    public static int bestLoop;
    public static int bossesDefeatedTotal;

    public static int startingGold => (UserData.coinsAllTime / 10) +
                                      (AchievementManager.This != null && AchievementManager.This.definitions != null
                                          ? AchievementManager.This.definitions
                                              .Where(d => d != null && d.State.unlocked)
                                              .Sum(d => d.rewardStartCoins)
                                          : 0);

    public static void LoadProgress()
    {
        GameProgressStorage.EnsureLoaded();
    }

    public static void SaveProgress()
    {
        GameProgressStorage.SaveFromUserData();
    }
}