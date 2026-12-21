using UnityEngine;

/// <summary>
/// boss hp phases; subclass only sets thresholds and phase changes
/// </summary>
[RequireComponent(typeof(Health))]
public abstract class BossStages : MonoBehaviour, IDeadCallbackReceiver
{
    // hp left 0..1 from high to low (e.g. 0.66, 0.33), shared with hp bar marks
    public abstract float[] healthLeftPercentStages { get; }

    public Health health;
    // last entered stage, -1 = before stage 0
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

    // optional death hook for subclasses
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
    // checks all in order so big hits run skipped stages too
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