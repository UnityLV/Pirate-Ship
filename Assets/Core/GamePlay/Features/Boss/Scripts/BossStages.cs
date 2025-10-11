using Ami.BroAudio;
using UnityEngine;

[RequireComponent(typeof(Health))]
public abstract class BossStages : MonoBehaviour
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
        health.HealthChanged += OnHealthChanged;
    }

    private void OnDisable()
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