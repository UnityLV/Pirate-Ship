using UnityEngine;

public class ObjectPoolParent : MonoBehaviour
{
    public Poolable poolPrefab;

    private void Awake()
    {
        poolPrefab.InitPool(transform);
    }
}