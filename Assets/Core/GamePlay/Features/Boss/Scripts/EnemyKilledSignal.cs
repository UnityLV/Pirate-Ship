using System;
using UnityEngine;

public class EnemyKilledSignal : MonoBehaviour
{
    public static event Action Trigger;
    public bool ShouldTrigger = true;
    private void OnDisable()
    {
        if (ShouldTrigger == false)
        {
            return;
        }
        //Debug.Log("EnemyKilledSignal");
        Trigger?.Invoke();
    }
}