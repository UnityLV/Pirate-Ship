using System;
using UnityEngine;

public class ProgressCalculator 
{
    public static float CalculateProgressNormalize()
    {
        float maxProgress = 3;
        float result = 0;
        
        //add passed bosses
        result += bossSpawner.nextBossIndex;//nex boss 1, means we killed one at index 0
        
        //add progress for next boss
        result += (bossTimer.killsForBoss - bossTimer.counter) / (float)bossTimer.killsForBoss; //how much for next boss
        result -= Boss.Current != null ? 1 : 0;
        return result / maxProgress;
    }
}
