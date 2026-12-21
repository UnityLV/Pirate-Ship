using System;
using System.Threading;
using Ami.BroAudio;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// player hp with damage sound, events and short hit-stop slow-mo
/// </summary>
public class PlayerHealth : Health
{
    [FormerlySerializedAs("playerDamage")] public SoundID playerDamageSound;
    [SerializeField] private float invulnerabilityDuration = 0.85f;
    [SerializeField] private float blinkInterval = 0.08f;

    private readonly FreezeTimeSystem freezeTime = new();
    private float invulnerableTimer;
    private float blinkTimer;
    private bool blinkDimmed;
    private SpriteRenderer[] cachedRenderers;

    public bool IsInvulnerable => invulnerableTimer > 0f;

    private void OnDisable()
    {
        invulnerableTimer = 0f;
        RestoreRenderersAlpha();
    }

    private void OnDestroy()
    {
        RestoreRenderersAlpha();
        freezeTime.CancelAndRestore();
    }

    private void Update()
    {
        if (invulnerableTimer <= 0f) return;

        invulnerableTimer -= Time.deltaTime;
        blinkTimer -= Time.deltaTime;

        if (invulnerableTimer <= 0f)
        {
            invulnerableTimer = 0f;
            RestoreRenderersAlpha();
            return;
        }

        if (blinkTimer <= 0f)
        {
            blinkTimer = blinkInterval;
            blinkDimmed = !blinkDimmed;
            SetRenderersAlpha(blinkDimmed ? 0.35f : 1f);
        }
    }

    public override bool TakeDamage(int damage)
    {
        if (damage > 0 && IsInvulnerable)
        {
            return false;
        }

        bool value = base.TakeDamage(damage);

        if (value)
        {
            PlaySound();
            Event.PlayerDamageTaken?.Invoke(damage);
            if (Alive)
            {
                if (invulnerabilityDuration > 0f)
                {
                    invulnerableTimer = invulnerabilityDuration;
                    blinkTimer = 0f;
                    blinkDimmed = false;
                    cachedRenderers = GetComponentsInChildren<SpriteRenderer>(true);
                }
                freezeTime.Freeze(destroyCancellationToken).Forget();
            }
        }

        return value;
    }

    private void PlaySound()
    {
        if (playerDamageSound.IsValid())
        {
            BroAudio.Play(playerDamageSound);
        }
    }

    private void SetRenderersAlpha(float alpha)
    {
        if (cachedRenderers == null) return;
        for (int i = 0; i < cachedRenderers.Length; i++)
        {
            var sr = cachedRenderers[i];
            if (sr == null) continue;
            var c = sr.color;
            c.a = alpha;
            sr.color = c;
        }
    }

    private void RestoreRenderersAlpha()
    {
        SetRenderersAlpha(1f);
        blinkDimmed = false;
        cachedRenderers = null;
    }

    protected override void Die()
    {
        invulnerableTimer = 0f;
        RestoreRenderersAlpha();
        freezeTime.CancelAndRestore();
        base.Die();
        Event.PlayerDead?.Invoke();
    }
}

/// <summary>
/// brief 0.1x slow-mo; version counter keeps overlapping hits from restoring timeScale early
/// </summary>
public class FreezeTimeSystem
{
    private int version;
    private bool isFreezing;

    // skips when already paused (timeScale == 0)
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