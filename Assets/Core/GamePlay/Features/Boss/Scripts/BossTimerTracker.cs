using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BossTimerTracker : MonoBehaviour
{
    public Slider slider;
    public int killsForBoss = 50;
    public int counter;
    public bool elapsed;

    private void OnEnable()
    {
        Reset();
        Event.EnemyKilled += EnemyKilledSignalOnTrigger;
    }

    private void OnDisable()
    {
        Event.EnemyKilled  -= EnemyKilledSignalOnTrigger;
    }
    
#if UNITY_EDITOR
    private void Update()
    {
        if (Keyboard.current.digit0Key.wasPressedThisFrame)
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
        
        slider.maxValue = killsForBoss;
        slider.value = killsForBoss - counter;
        
        if (counter == 0)
        {
            Debug.Log($"Spawn boss time");
            elapsed = true;
        }
    }

    public void Reset()
    {
        counter = killsForBoss;
        
        slider.maxValue = killsForBoss;
        slider.value = 0;
    }
}