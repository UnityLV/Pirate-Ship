using UnityEngine;
using UnityEngine.UI;

public class BossTimerTracker : MonoBehaviour
{
    public Slider slider;
    public int killsForBoss = 50;
    public int counter;
    public bool isTimerEnd;

    private void OnEnable()
    {
        Reset();
        EnemyKilledSignal.Trigger += EnemyKilledSignalOnTrigger;
    }

    private void OnDisable()
    {
        EnemyKilledSignal.Trigger -= EnemyKilledSignalOnTrigger;
    }

    private void LateUpdate()
    {
        isTimerEnd = false;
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
            isTimerEnd = true;
        }
    }

    public void Reset()
    {
        counter = killsForBoss;
        
        slider.maxValue = killsForBoss;
        slider.value = 0;
    }
}