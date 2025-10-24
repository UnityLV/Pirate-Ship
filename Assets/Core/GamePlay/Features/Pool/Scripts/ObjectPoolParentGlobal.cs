using UnityEngine;

public class ObjectPoolParentGlobal : MonoBehaviour
{
    private void Awake()
    {
        AutoPool.SetDefaultPoolParen(transform);
    }
}