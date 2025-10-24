using UnityEngine;

public class InstantiatePoolable : MonoBehaviour
{
    public Poolable toSpawn;
    public void Instantiate()
    {
        toSpawn.InstantiateFromPool(transform.position);
    }
}