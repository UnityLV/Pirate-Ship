using UnityEngine;

public class TriggerEnemyDeadEventOnDeath : MonoBehaviour, IDeadCallback
{
    public void OnDead()
    {
        Event.EnemyKilled?.Invoke();
    }
}