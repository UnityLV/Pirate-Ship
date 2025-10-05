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
        GameEventBus.OnBossKilled?.Invoke(bossSpawner.LastSpawnedBossId);
    }

    public override void OnLogic()
    {
    }

    public override void OnExit()
    {
        Debug.Log("WinBossBattleState OnExit");
    }
}