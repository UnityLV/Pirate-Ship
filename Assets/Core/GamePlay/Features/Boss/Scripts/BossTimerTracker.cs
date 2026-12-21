using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BossTimerTracker : MonoBehaviour
{
    public Slider slider;
    [SerializeField] private int killsForBoss = 50;
    [SerializeField] private int counter;
    public bool elapsed;
    private bool initialized;
    public float ProgressNormalized => killsForBoss > 0 ? Mathf.Clamp01((killsForBoss - counter) / (float)killsForBoss) : 1f;

    private void Awake()
    {
        if (!initialized)
        {
            Reset();
        }
    }

    private void OnEnable()
    {
        if (!initialized)
        {
            Reset();
        }
        else
        {
            SyncSlider();
        }
        Event.EnemyKilled += EnemyKilledSignalOnTrigger;
    }

    private void OnDisable()
    {
        Event.EnemyKilled -= EnemyKilledSignalOnTrigger;
    }
    
#if UNITY_EDITOR
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.digit0Key.wasPressedThisFrame)
        {
            elapsed = true;
        }
    }
#endif

    private void LateUpdate()
    {
        elapsed = false;
    }

    private void EnemyKilledSignalOnTrigger()
    {
        if (counter <= 0)
        {
            return;
        }

        counter--;
        SyncSlider();
        
        if (counter == 0)
        {
            Debug.Log($"Spawn boss time");
            elapsed = true;
        }
    }

    private void SyncSlider()
    {
        if (slider == null) return;
        slider.maxValue = killsForBoss;
        slider.value = killsForBoss - counter;
    }

    public void Reset()
    {
        initialized = true;
        elapsed = false;
        counter = killsForBoss;
        SyncSlider();
    }
}