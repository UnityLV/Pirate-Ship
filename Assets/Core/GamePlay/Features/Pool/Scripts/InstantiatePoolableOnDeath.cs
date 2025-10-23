using UnityEngine;

public class InstantiatePoolableOnDeath : MonoBehaviour , IDeadCallbackReceiver
{
    public Poolable toSpawn;
    public void OnDead()
    {
        toSpawn.InstantiateFromPool(transform.position);
    }
}