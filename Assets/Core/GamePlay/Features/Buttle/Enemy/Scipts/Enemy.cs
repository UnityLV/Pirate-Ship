using System;
using UnityEngine;

[RequireComponent(typeof(TriggerEnemyDeadEventOnDeath))]
public class Enemy : MonoBehaviour
{
    public bool isVisible = false;
    public Vector2 velocity = Vector2.zero;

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