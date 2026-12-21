using UnityEngine;

/// <summary>
/// registers active enemy in enemyCollection while enabled
/// </summary>
[RequireComponent(typeof(TriggerEnemyDeadEventOnDeath))]
public class Enemy : MonoBehaviour
{
    public bool isVisible => component != null && component.isVisible;
    public bool IsAlive => health == null || (health.enabled && health.Alive);
    public VisibleCheck component;
    private Health health;
    public Vector2 velocity = Vector2.zero;

    private void OnValidate()
    {
        component = GetComponentInChildren<VisibleCheck>();
    }

    private void Awake()
    {
        component ??= GetComponentInChildren<VisibleCheck>();
        TryGetComponent(out health);
    }

    private void OnEnable()
    {
        enemyCollection.FuckMe(this);
    }

    private void OnDisable()
    {
        enemyCollection.ForgetMe(this);
    }
}