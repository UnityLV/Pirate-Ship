using System;
using Core.GamePlay.Features.Tools.Scripts;
using Sirenix.OdinInspector;
using UnityEngine;

/// <summary>
/// spawn heart that will move to empty heart spot in UI, and on reach empty heart element in UI it heals player and disabled it self
/// </summary>
public class Heal : InstantiatePoolableOnTrigger
{
    protected override void OnTriggerEnter2D(Collider2D other)
    {
        //health at max amount already
        if (healAnimation.CanUsefullyHeal() == false)
        {
            return;
        }

        base.OnTriggerEnter2D(other);
    }
}