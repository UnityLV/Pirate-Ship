using UnityEngine;

public class TriggerEnemyDeadEventOnDeath : MonoBehaviour, IDeadCallback
{
    public void OnDead()
    {
        GameEventBus.EnemyKilled?.Invoke();
    }
}