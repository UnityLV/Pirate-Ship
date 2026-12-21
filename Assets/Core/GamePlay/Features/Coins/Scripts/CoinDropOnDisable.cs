using UnityEngine;

/// <summary>
/// drops coins when disabled in gameplay (skips scene unload and quit)
/// </summary>
public class CoinDropOnDisable : CoinDropSource
{
    public void OnDisable()
    {
        if (!this.IsAliveInGameplay()) return;
        Drop();
    }
}