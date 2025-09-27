using DG.Tweening;
using UnityEngine;
using UnityHFSM;

public class BossSpawnAndArriveState : StateBase<string>
{
   

    public BossSpawnAndArriveState() : base(true)
    {
        
    }

    public override void OnEnter()
    {
        Debug.Log("BossSpawnAndArriveState OnEnter");
        //
        Boss boss = CreateBossInPassiveState();
        Vector3 arrivePosition = CalculateBossArrivePosition(boss);
        float arriveTime = 1;
        boss.transform.DOMove(arrivePosition, arriveTime)
            .OnKill(() => { fsm.StateCanExit(); })
            .OnComplete(() => { fsm.StateCanExit(); })
            .SetUpdate(false).SetEase(Ease.Linear);
        
        joystick.gameObject.SetActive(true);
    }

    private Boss CreateBossInPassiveState()
    {
        Boss boss = bossSpawner.Spawn();
        if (boss.TryGetComponent(out BossMovement bossMovement))
        {
            bossMovement.enabled = false;
        }
        
        if (boss.TryGetComponent(out Shooting shooting))
        {
            shooting.enabled = false;
        }
        
        if (boss.TryGetComponent(out Health health))
        {
            health.enabled = false;
        }

        return boss;
    }

    public override void OnLogic()
    {
    }

    public override void OnExit()
    {
        Debug.Log("BossSpawnAndArriveState OnExit");
    }

    private Vector3 CalculateBossArrivePosition(Boss boss)
    {
        //get top camera position
        //slide down fill boss height 
        Vector2 topCameraPosition = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 1, 0));
        float bossHeight = boss.GetComponentInChildren<Renderer>().bounds.size.y;
        return topCameraPosition + Vector2.down * bossHeight;
    }
}