using System;
using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;


public class GoldChest : MonoBehaviour
{
    public static GoldChest Current;
    public bool visible;
    private void Awake()
    {
        Current = this;
        goldChestNavigation.Enable();
    }

    private void OnBecameVisible()
    {
        goldChestNavigation.Disable();
        visible = true;
    }

    private void OnBecameInvisible()
    {
        goldChestNavigation.Enable();
        visible = false;
    }

    private void OnDestroy()
    {
        goldChestNavigation.Disable();
        Current = null;
    }
}