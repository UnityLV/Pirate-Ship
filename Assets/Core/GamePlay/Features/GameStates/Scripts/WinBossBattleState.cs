using System;
using UnityEngine;
using UnityHFSM;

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
        bool completedLoop = bossSpawner != null && bossSpawner.IsFinalBossInLoop;
        if (completedLoop)
        {
            int loop = bossSpawner.CurrentLoop;
            UserData.bestLoop = Math.Max(UserData.bestLoop, loop);
            Event.LoopCompleted?.Invoke(loop);
        }

        UserData.SaveProgress();
        Event.BossKilled?.Invoke(bossId);
    }

    public override void OnExit()
    {
        Debug.Log("WinBossBattleState OnExit");
    }
}