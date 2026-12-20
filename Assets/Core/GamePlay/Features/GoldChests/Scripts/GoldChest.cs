using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;


public class GoldChest : MonoBehaviour
{
    public static GoldChest Current;
    public bool visible;
    private void Awake()
    {
        Current = this;
        if (goldChestNavigation != null) goldChestNavigation.Enable();
    }

    private void OnBecameVisible()
    {
        if (goldChestNavigation != null) goldChestNavigation.Disable();
        visible = true;
    }

    private void OnBecameInvisible()
    {
        if (goldChestNavigation != null) goldChestNavigation.Enable();
        visible = false;
    }

    private void OnDestroy()
    {
        if (goldChestNavigation != null && Current == this) goldChestNavigation.Disable();
        if (Current == this) Current = null;
    }
}