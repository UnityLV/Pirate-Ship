using System;
using UnityEngine;

public class BossTimerTracker : MonoBehaviour
{
    public int killsForBoss = 50;
    public int counter;
    public static event Action OnBossTimerEnd;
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
        if (counter == 0)
        {
            Debug.Log($"Spawn boss time");
            isTimerEnd = true;
            OnBossTimerEnd?.Invoke();
        }
    }

    public void Reset()
    {
        counter = killsForBoss;
    }
}