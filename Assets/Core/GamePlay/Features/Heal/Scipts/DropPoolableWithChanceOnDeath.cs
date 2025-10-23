using UnityEngine;

public class DropPoolableWithChanceOnDeath : MonoBehaviour, IDeadCallbackReceiver
{
    public Poolable prefab;
    [Range(0f, 1f)] public float chance = 0.1f;

    public void OnDead()
    {
        if (playerHelath.Full == false && Random.value < chance)
        {
            prefab.InstantiateFromPool(transform.position);
        }
    }
}