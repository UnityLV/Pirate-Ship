using UnityEngine;


public class DestroyOnDead : MonoBehaviour, IDeadCallbackReceiver
{
    public void OnDead()
    {
        Destroy(gameObject);
        
    }
}