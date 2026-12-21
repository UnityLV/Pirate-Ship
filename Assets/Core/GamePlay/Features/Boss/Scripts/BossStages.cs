using UnityEngine;

[RequireComponent(typeof(Health))]
public abstract class BossStages : MonoBehaviour, IDeadCallbackReceiver
{
    public abstract float[] healthLeftPercentStages { get; }

    public Health health;
    private int stage = -1;

    protected virtual void OnValidate()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        stage = -1;
        health.HealthChanged += OnHealthChanged;
    }

    public void OnDead()
    {
        OnBossDead();
    }

    protected virtual void OnBossDead()
    {
    }

    protected void FireDeathBurst(Shooting shooter)
    {
        if (player != null && shooter != null)
        {
            shooter.Shoot();
        }
    }

    protected virtual void OnDisable()
    {
        health.HealthChanged -= OnHealthChanged;
    }
    // 0.66 0.33
    private void OnHealthChanged(int delta)
    {
        for (int i = 0; i < healthLeftPercentStages.Length; i++)
        {
            if (healthLeftPercentStages[i] > health.healthNormalize && stage < i)
            {
                stage = i;
                EnterStage(i);
                Event.BossStageChanges?.Invoke();
            }
        }
    }

    protected abstract void EnterStage(int index);

}