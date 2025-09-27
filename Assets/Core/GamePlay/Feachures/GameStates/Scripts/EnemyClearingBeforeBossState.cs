using UnityEngine;
using UnityHFSM;

public class EnemyClearingBeforeBossState : StateBase<string>
{
    private StateMachine sm;

    public EnemyClearingBeforeBossState(StateMachine sm) : base(true)
    {
        this.sm = sm;
    }

    public override void OnEnter()
    {
        Debug.Log("EnemyClearingState OnEnter");
        DisableSpawners();
    }

    private static void DisableSpawners()
    {
        foreach (var enemySpawner in Object.FindObjectsByType<EnemySpawner>(FindObjectsInactive.Include,
                     FindObjectsSortMode.None))
        {
            enemySpawner.enabled = false;
        }
    }

    public override void OnLogic()
    {
        if (enemyCollection.Count == 0)
        {
            sm.StateCanExit();
        }
    }

    public override void OnExit()
    {
        Debug.Log("EnemyClearingState OnExit");
    }
}