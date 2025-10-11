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
        Event.BossKilled?.Invoke(bossSpawner.LastSpawnedBossId);
    }

  

    public override void OnExit()
    {
        Debug.Log("WinBossBattleState OnExit");
    }
}