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
            Event.PlayerDamageTaken?.Invoke(damage);
        }

        return value;
    }
}