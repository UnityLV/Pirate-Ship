using UnityEngine;
using UnityEngine.Events;

public class Boss : MonoBehaviour
{
    
    public static Boss Current;

    private void Awake()
    {
        Current = this;
    }

    private void OnDestroy()
    {
        Current = null;
    }
}