using UnityEngine;

public class GiveDamageOnTrigger : MonoBehaviour
{
    public int damageAmount = 10;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Health health = collision.GetComponent<Health>();
  

        if (health != null && health.enabled)
        {
            health.TakeDamage(damageAmount);
        }
    }
}