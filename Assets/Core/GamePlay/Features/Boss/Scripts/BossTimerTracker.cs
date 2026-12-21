using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// counts enemy kills left before next boss and updates slider
/// sets elapsed = true for one frame when counter hits 0
/// </summary>
public class BossTimerTracker : MonoBehaviour
{
    public Slider slider;
    [SerializeField] private int killsForBoss = 50;
    [SerializeField] private int minKillsForBoss = 15;
    [SerializeField] private int counter;
    private int currentKillsForBoss;
    public bool elapsed;
    private bool initialized;
    // 0 at start, 1 when ready for boss
    public float ProgressNormalized => currentKillsForBoss > 0 ? Mathf.Clamp01((currentKillsForBoss - counter) / (float)currentKillsForBoss) : 1f;

    private void Awake()
    {
        if (!initialized)
        {
            Reset();
        }
    }

    // resets only on first start so re-enabling keeps progress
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
    // editor shortcut: press 0 to trigger boss right away
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.digit0Key.wasPressedThisFrame)
        {
            elapsed = true;
        }
    }
#endif

    // clear at end of frame so elapsed works as a one-frame signal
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
        slider.maxValue = currentKillsForBoss;
        slider.value = currentKillsForBoss - counter;
    }

    public void Reset()
    {
        initialized = true;
        elapsed = false;
        int loop = bossSpawner != null ? Mathf.Max(1, bossSpawner.CurrentLoop) : 1;
        // NG+ loop scaling: boss timer gets faster each loop (matching Frantic Frigates)
        currentKillsForBoss = loop > 1
            ? Mathf.Max(minKillsForBoss, Mathf.RoundToInt(killsForBoss * Mathf.Pow(0.85f, loop - 1)))
            : killsForBoss;
        counter = currentKillsForBoss;
        SyncSlider();
    }
}