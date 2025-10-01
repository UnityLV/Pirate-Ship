using UnityEngine;

public class DisableOnDead : MonoBehaviour, IDeadCallback
{
    public void OnDead()
    {
        gameObject.SetActive(false);
    }
}