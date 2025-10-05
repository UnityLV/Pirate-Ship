using System;
using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;


public class GoldChest : MonoBehaviour
{
    public static GoldChest Current;

    private void Awake()
    {
        Current = this;
        goldChestNavigation.Enable();
    }

    private void OnBecameVisible()
    {
        goldChestNavigation.Disable();
    }

    private void OnBecameInvisible()
    {
        goldChestNavigation.Enable();
    }

    private void OnDestroy()
    {
        goldChestNavigation.Disable();
        Current = null;
    }
}