using System;
using UnityEngine;

public class PlayerDamageCameraEffect : MonoBehaviour
{
    
    private void OnEnable()
    {
        playerHelath.HealthChanged += OnPlayerHealthChanged;
    }

    private void OnDisable()
    {
        playerHelath.HealthChanged -= OnPlayerHealthChanged;
    }

    private void OnPlayerHealthChanged(int delta)
    {
        if (delta >= 0)//if heal
        {
            return;
        }
    }
}