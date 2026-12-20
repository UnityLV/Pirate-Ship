using UnityEngine;

[DefaultExecutionOrder(-10)]
public class ObjectPoolPreheat : MonoBehaviour
{
    public Poolable prefat;
    public int count = 10;

    private void Awake()
    {
        prefat.Preheat(count);
    }
}