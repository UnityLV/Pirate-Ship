using UnityEngine;
using UnityHFSM;

/// <summary>
/// turns off all enemy spawners so remaining enemies can be cleared before boss arrives
/// </summary>
public class EnemyClearingBeforeBossState : StateBase<string>
{
    private StateMachine sm;

    public EnemyClearingBeforeBossState(StateMachine sm) : base(false)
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
    

    public override void OnExit()
    {
        Debug.Log("EnemyClearingState OnExit");
    }
}