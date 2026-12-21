using System;
using System.Threading;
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
        if (getDamageOnStart > 0)
        {
            TakeDamage(getDamageOnStart);
        }
    }

    private void OnDestroy()
    {
        freezeTime.CancelAndRestore();
    }

    public override bool TakeDamage(int damage)
    {
        bool value = base.TakeDamage(damage);

        if (value)
        {
            if (playerDamage.IsValid())
            {
                BroAudio.Play(playerDamage);
            }
            Event.PlayerDamageTaken?.Invoke(damage);
            if (Alive)
            {
                freezeTime.Freeze(destroyCancellationToken).Forget();
            }
        }

        return value;
    }

    protected override void Die()
    {
        freezeTime.CancelAndRestore();
        base.Die();
        Event.PlayerDead?.Invoke();
    }
}

public class FreezeTimeSystem
{
    private int version;
    private bool isFreezing;

    public async UniTaskVoid Freeze(CancellationToken token)
    {
        int currentVersion = ++version;
        if (!isFreezing && Time.timeScale <= 0f)
        {
            return;
        }

        isFreezing = true;
        Time.timeScale = 0.1f;
        bool canceled = await UniTask.WaitForSeconds(0.1f, ignoreTimeScale: true, cancellationToken: token)
            .SuppressCancellationThrow();

        if (!canceled && currentVersion == version && isFreezing)
        {
            isFreezing = false;
            if (Time.timeScale > 0f)
            {
                Time.timeScale = 1f;
            }
        }
    }

    public void CancelAndRestore()
    {
        version++;
        if (isFreezing)
        {
            isFreezing = false;
            if (Time.timeScale > 0f)
            {
                Time.timeScale = 1f;
            }
        }
    }
}