using UnityEngine;

public class Heal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject != player.gameObject)
        {
            return;
        }
        
        playerHelath.Heal(1);
        Destroy(gameObject);
    }

}
