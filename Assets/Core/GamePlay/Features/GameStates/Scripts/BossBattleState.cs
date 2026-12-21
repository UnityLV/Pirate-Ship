using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;
using UnityHFSM;

/// <summary>
/// activates spawned boss, binds its hp bar and resets boss timer on exit
/// </summary>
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
        if (bossHelathSlider != null) bossHelathSlider.gameObject.SetActive(false);
        if (bossStatesSlider != null) bossStatesSlider.gameObject.SetActive(false);
    }
}