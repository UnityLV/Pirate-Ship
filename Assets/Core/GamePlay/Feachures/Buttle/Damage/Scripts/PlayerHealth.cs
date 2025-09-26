using System;
using UnityEngine;

public class PlayerHealth : Health
{
    protected override void Die()
    {
        gameObject.SetActive(false);
    }
}