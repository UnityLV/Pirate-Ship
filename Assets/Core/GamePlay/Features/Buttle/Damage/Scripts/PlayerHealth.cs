using Ami.BroAudio;

public class PlayerHealth : Health
{
    public SoundID playerDamage;

    public override bool TakeDamage(int damage)
    {
        bool value = base.TakeDamage(damage);

        if (value)
        {
            BroAudio.Play(playerDamage);
            GameEventBus.OnPlayerDamageTaken?.Invoke(damage);
        }

        return value;
    }
}