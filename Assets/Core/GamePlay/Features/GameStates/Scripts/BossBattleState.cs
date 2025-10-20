using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;
using UnityHFSM;

public class BossBattleState : StateBase<string>
{
    public BossBattleState() : base(false)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("BossBattleState OnEnter");
        //
        Boss boss = Boss.Current;

        boss.EnableAllComponents();

        boss.LinkBossHealthToBossProgressSlider();

        Event.BossBattleStarted?.Invoke(bossSpawner.LastSpawnedBossId);
    }


    public override void OnExit()
    {
        Debug.Log("BossBattleState OnExit");
        bossTimer.Reset();
        bossHelathSlider?.gameObject?.SetActive(false);
        bossStatesSlider?.gameObject?.SetActive(false);
    }
}