using Core.GamePlay.Features.Tools.Scripts;
using Unity.VisualScripting;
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

        if (boss.TryGetComponent(out Health health))
        {
            health.healthSlider = bossHelathSlider;

            bossHelathSlider.value = bossHelathSlider.maxValue;
            bossHelathSlider.Enable();

            bossStatesSlider.TryEnableMarks(boss);
        }
        
        GameEventBus.OnBossButtleStarted?.Invoke(bossSpawner.LastSpawnedBossId);
    }

    public override void OnLogic()
    {
    }

    public override void OnExit()
    {
        Debug.Log("BossBattleState OnExit");
        bossTimer.Reset();
        bossHelathSlider?.gameObject?.SetActive(false);
        bossStatesSlider?.gameObject?.SetActive(false);
    }
}