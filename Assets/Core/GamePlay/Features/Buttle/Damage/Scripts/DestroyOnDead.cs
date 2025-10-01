using UnityEngine;


public class DestroyOnDead : MonoBehaviour, IDeadCallback
{
    public void OnDead()
    {
        Destroy(gameObject);
        
    }
}