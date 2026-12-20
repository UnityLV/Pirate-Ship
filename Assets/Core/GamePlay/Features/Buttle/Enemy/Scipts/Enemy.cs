using UnityEngine;

[RequireComponent(typeof(TriggerEnemyDeadEventOnDeath))]
public class Enemy : MonoBehaviour
{
    public bool isVisible => component.isVisible;
    public VisibleCheck component;
    public Vector2 velocity = Vector2.zero;

    private void OnValidate()
    {
        component = GetComponentInChildren<VisibleCheck>();
    }

    private void Awake()
    {
        component ??= GetComponentInChildren<VisibleCheck>();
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