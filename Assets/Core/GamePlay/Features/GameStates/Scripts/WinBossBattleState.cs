using System;
using UnityEngine;
using UnityHFSM;

/// <summary>
/// persists boss kill count and loop completion, then fires LoopCompleted / BossKilled events
/// </summary>
public class WinBossBattleState : StateBase<string>
{
    public WinBossBattleState() : base(false)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("WinBossBattleState OnEnter");

        UserData.LoadProgress();
        UserData.bossesDefeatedTotal++;

        int bossId = bossSpawner != null ? bossSpawner.LastSpawnedBossId : 0;
        UnlockShopStockForBoss(bossId);
        bool completedLoop = bossSpawner != null && bossSpawner.IsFinalBossInLoop;
        if (completedLoop)
        {
            int loop = bossSpawner.CurrentLoop;
            UserData.bestLoop = Math.Max(UserData.bestLoop, loop);
            Event.LoopCompleted?.Invoke(loop);
            bossSpawner.AdvanceToNextLoop();
            if (bossTimer != null)
            {
                bossTimer.Reset();
            }
        }

        UserData.SaveProgress();
        Event.BossKilled?.Invoke(bossId);
    }

    // Unlock one new shop row per boss killed (matches Frantic Frigates 5x4 shop: Start->row 1, B1->row 2, B2->row 3, B3->row 4)
    private static void UnlockShopStockForBoss(int bossId)
    {
        if (userData == null) return;
        int defeatedCount = bossSpawner != null && bossSpawner.SpawnedBossCount > 0
            ? bossSpawner.SpawnedBossCount
            : bossId + 1;
        int targetProgression = Mathf.Clamp(defeatedCount, 0, 3);
        int previousLevel = userData.BossProgressionLevel;
        if (targetProgression > previousLevel)
        {
            userData.BossProgressionLevel = targetProgression;
            if (IncreaseBossProgressionOnDead.HasNewlyUnlockedShopItem(previousLevel, userData.BossProgressionLevel))
            {
                Event.ShopNewStockUnlocked?.Invoke(userData.BossProgressionLevel);
            }
        }
    }

    public override void OnExit()
    {
        Debug.Log("WinBossBattleState OnExit");
    }
}