using Ami.BroAudio;
using Cysharp.Threading.Tasks;
using UnityEngine;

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
            FreezeTime().Forget();
        }

        return value;
    }

    private async UniTaskVoid FreezeTime()
    {
        Time.timeScale = 0.1f;
        await UniTask.WaitForSeconds(0.1f);
        Time.timeScale = 1;
    }
}