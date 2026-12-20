using UnityEngine;

[RequireComponent(typeof(Health))]
public abstract class BossStages : MonoBehaviour
{
    public abstract float[] healthLeftPercentStages { get; }
    
    private static bool isQuitting;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        isQuitting = false;
        Application.quitting -= OnAppQuitting;
        Application.quitting += OnAppQuitting;
    }

    private static void OnAppQuitting() => isQuitting = true;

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

    protected bool CanFireDeathBurst(Shooting shooter)
    {
        return !isQuitting && gameObject.scene.isLoaded && player != null && shooter != null;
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