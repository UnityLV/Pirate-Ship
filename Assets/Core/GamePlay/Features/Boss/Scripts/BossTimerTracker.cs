using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// time-based Boss Arrival bar (matches Frantic Frigates): fills steadily during active gameplay,
/// pauses when Shop/Menu/Modal is open, and speeds up on NG+ loops.
/// sets elapsed = true when remainingTime hits 0 until Reset() is called
/// </summary>
public class BossTimerTracker : MonoBehaviour
{
    public Slider slider;
    [SerializeField] private float bossArrivalSeconds = 45f;
    [SerializeField] private float minArrivalSeconds = 20f;
    [SerializeField] private float remainingTime;
    private float currentDuration;
    public bool elapsed;
    private bool initialized;

    public float CurrentDuration => currentDuration;
    // 0 at start, 1 when ready for boss
    public float ProgressNormalized => currentDuration > 0f
        ? Mathf.Clamp01((currentDuration - remainingTime) / currentDuration)
        : 1f;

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
    }

    private void Update()
    {
#if UNITY_EDITOR
        // editor shortcut: press 0 to trigger boss right away
        if (Keyboard.current != null && Keyboard.current.digit0Key.wasPressedThisFrame)
        {
            elapsed = true;
            remainingTime = 0f;
            SyncSlider();
            return;
        }
#endif
        if (elapsed || Time.timeScale <= 0f || Boss.Current != null)
        {
            return;
        }

        remainingTime = Mathf.Max(0f, remainingTime - Time.deltaTime);
        SyncSlider();

        if (remainingTime <= 0f)
        {
            Debug.Log("Spawn boss time");
            elapsed = true;
        }
    }

    private void SyncSlider()
    {
        if (slider == null) return;
        slider.maxValue = currentDuration;
        slider.value = currentDuration - remainingTime;
    }

    public void Reset()
    {
        initialized = true;
        elapsed = false;
        int loop = bossSpawner != null ? Mathf.Max(1, bossSpawner.CurrentLoop) : 1;
        // NG+ loop scaling: boss arrives faster each loop (matching Frantic Frigates)
        currentDuration = loop > 1
            ? Mathf.Max(minArrivalSeconds, bossArrivalSeconds * Mathf.Pow(0.85f, loop - 1))
            : bossArrivalSeconds;
        remainingTime = currentDuration;
        SyncSlider();
    }
}