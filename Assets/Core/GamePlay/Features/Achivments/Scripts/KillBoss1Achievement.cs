using UnityEngine;



// Убей босса уровня 1
[CreateAssetMenu(menuName = "Achievements/Kill Boss 1")]
public class KillBoss1Achievement : AchievementDefinition
{
    protected override void Subscribe()
    {
        IsIncremental = false;
        Target = 1;
        GameEventBus.OnBossKilled += OnBossKilled;
    }

    protected override void Unsubscribe()
    {
        GameEventBus.OnBossKilled -= OnBossKilled;
    }

    private void OnBossKilled(int bossIndex)
    {
        if (bossIndex == 0) Unlock();
    }
}