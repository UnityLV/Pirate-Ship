using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUi : MonoBehaviour
{
    public Sprite healthSprite;
    public Sprite noHelathSprite;

    public Image[] healths;

    private void OnEnable()
    {
        playerHelath.HealthChanged += SetHealth;
    }

    private void Start()
    {
        SetHealth(playerHelath.currentHealth);
    }

    private void OnDisable()
    {
        playerHelath.HealthChanged -= SetHealth;
    }

    private void SetHealth(int delta)
    {
        int newHealth = playerHelath.currentHealth;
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