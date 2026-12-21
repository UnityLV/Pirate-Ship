using System;
using System.Collections.Generic;
using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// syncs heart icons to player health and spawns pooled fx on changes
/// </summary>
public class PlayerHealthUi : MonoBehaviour
{
    public Poolable onHeartRestored;
    public Poolable onHeartDamaged;
    
    public Sprite healthSprite;
    public Sprite noHelathSprite;

    public Image[] healths;

    private void OnEnable()
    {
        playerHelath.HealthChanged += SetHealth;
    }

    private void Start()
    {
        SetHealth(0);
    }

    private void OnDisable()
    {
        if (playerHelath != null)
        {
            playerHelath.HealthChanged -= SetHealth;
        }
    }

    // delta == 0 skips restore/damage fx on initial sync
    private void SetHealth(int delta)
    {
        int newHealth = Math.Clamp(playerHelath.CurrentHealth, 0, healths.Length);
        int maxHealth = Math.Clamp(playerHelath.maxHealth, 0, healths.Length);

        for (int i = 0; i < maxHealth; i++)
        {
            healths[i].Enable();
        }

        for (int i = maxHealth; i < healths.Length; i++)
        {
            healths[i].Disable();
        }

        newHealth = Math.Min(newHealth, maxHealth);
        for (int i = 0; i < newHealth; i++)
        {
            if (delta != 0 && healths[i].sprite != healthSprite && onHeartRestored != null)
            {
                onHeartRestored.InstantiateFromPool(healths[i].transform.position);
            }
            healths[i].color = Color.white;
            healths[i].sprite = healthSprite;
        }

        for (int i = newHealth; i < maxHealth; i++)
        {
            if (noHelathSprite == null)
            {
                healths[i].color = Color.clear;
            }
            else
            {
                if (delta != 0 && healths[i].sprite != noHelathSprite && onHeartDamaged != null)
                {
                    onHeartDamaged.InstantiateFromPool(healths[i].transform.position);
                }
                healths[i].color = Color.white;
                healths[i].sprite = noHelathSprite;
            }
        }
    }
}