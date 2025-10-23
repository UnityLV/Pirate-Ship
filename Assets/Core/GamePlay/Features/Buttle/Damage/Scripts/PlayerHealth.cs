using System;
using Ami.BroAudio;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerHealth : Health
{
    public SoundID playerDamage;
    private readonly FreezeTimeSystem freezeTime = new();
    public int getDamageOnStart;

    private void Start()
    {
        TakeDamage(getDamageOnStart);
    }

    public override bool TakeDamage(int damage)
    {
        bool value = base.TakeDamage(damage);

        if (value)
        {
            BroAudio.Play(playerDamage);
            Event.PlayerDamageTaken?.Invoke(damage);
            freezeTime.Freeze().Forget();
        }

        return value;
    }

    protected override void Die()
    {
        base.Die();
        Event.PlayerDead?.Invoke();
    }
}

public class FreezeTimeSystem
{
    private int version;

    public async UniTaskVoid Freeze()
    {
        int version = ++this.version;
        Time.timeScale = 0.1f;
        await UniTask.WaitForSeconds(0.1f);
        if (version == this.version)
        {
            Time.timeScale = 1;
        }
    }
}