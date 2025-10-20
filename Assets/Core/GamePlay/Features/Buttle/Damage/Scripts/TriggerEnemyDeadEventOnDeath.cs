using UnityEngine;

public class TriggerEnemyDeadEventOnDeath : MonoBehaviour, IDeadCallbackReceiver
{
    public void OnDead()
    {
        Event.EnemyKilled?.Invoke();
    }
}