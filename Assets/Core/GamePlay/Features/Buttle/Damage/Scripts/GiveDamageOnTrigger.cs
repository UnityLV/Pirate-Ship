using UnityEngine;

/// <summary>
/// deals damage on trigger enter; bakes playerDamageIncrement once in Awake
/// </summary>
public class GiveDamageOnTrigger : MonoBehaviour
{
    public int damageAmount = 10;
    public bool applyPlayerDamageIncrement = false;
    public static int playerDamageIncrement = 0;//from upgrades

    private void Awake()
    {
        if (applyPlayerDamageIncrement) damageAmount += playerDamageIncrement;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Health health = collision.GetComponent<Health>();

        if (health != null && health.enabled)
        {
            health.TakeDamage(damageAmount);
        }
    }
}