using Ami.BroAudio;
using UnityEngine;
using UnityHFSM;
using Transition = Ami.BroAudio.Transition;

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