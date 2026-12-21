using UnityEngine;

public class CoinDropOnDisable : CoinDropSource
{
    public void OnDisable()
    {
        if (!this.IsAliveInGameplay()) return;
        Drop();
    }
}