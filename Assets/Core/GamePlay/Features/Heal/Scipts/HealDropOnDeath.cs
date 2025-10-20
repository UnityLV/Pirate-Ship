using UnityEngine;

public class HealDropOnDeath : MonoBehaviour ,IDeadCallbackReceiver
{
    public Heal prefab;
    
    public void OnDead()
    {
        float chance = 0.1f;

        if (playerHelath.Full == false && Random.value < chance)
        {
            Heal? coin = Instantiate(prefab, transform.position, Quaternion.identity);
        }
    }
}
