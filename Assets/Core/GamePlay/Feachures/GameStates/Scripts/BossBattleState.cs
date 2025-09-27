using DG.Tweening;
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

        if (boss.TryGetComponent(out BossMovement bossMovement))
        {
            bossMovement.enabled = true;
        }

        if (boss.TryGetComponent(out Shooting shooting))
        {
            shooting.enabled = true;
        }
        
        if (boss.TryGetComponent(out Health health))
        {
            health.enabled = true;
        }
    }

    public override void OnLogic()
    {
        
    }

    public override void OnExit()
    {
        Debug.Log("BossBattleState OnExit");
        bossTimer.Reset();
    }
}