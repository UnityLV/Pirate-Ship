using System;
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

    private async void OnEnable()
    {
        try
        {
            while (enemyCollection == null)
            {
                await Awaitable.NextFrameAsync();
            }

            enemyCollection.FuckMe(this);
        }
        catch (Exception e)
        {
            Debug.LogError("Error");
        }
    }

    private void OnDisable()
    {
        enemyCollection.ForgetMe(this);
    }
}