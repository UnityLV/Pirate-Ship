using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUi : MonoBehaviour
{
    public Sprite healthSprite;
    public Sprite noHelathSprite;
    
    public Image[] healths;
    public PlayerHealth health;

    private void OnEnable()
    {
        
        health.HealthChanged += SetHealth;
    }

    private void Start()
    {
        SetHealth(health.currentHealth);
    }

    private void OnDisable()
    {
        health.HealthChanged -= SetHealth;
    }

    private void SetHealth(int newHealth)
    {
        newHealth = Math.Min(healths.Length, newHealth);
        for (int i = 0; i < newHealth; i++)
        {
            healths[i].sprite = healthSprite;
        }

        for (int i = newHealth; i < healths.Length; i++)
        {
            if (noHelathSprite == null)
            {
                healths[i].color = Color.clear;
            }
            else
            {
                healths[i].sprite = noHelathSprite;
            }
           
        }
    }
}