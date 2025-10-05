public class PlayerHealth : Health
{
    public override bool TakeDamage(int damage)
    {
        bool value = base.TakeDamage(damage);

        if (value)
        {
            GameEventBus.OnPlayerDamageTaken?.Invoke(damage);
        }
        return value;
    }
}