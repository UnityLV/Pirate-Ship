using UnityEngine;



// Убей босса уровня 1
[CreateAssetMenu(menuName = "Achievements/Kill Boss 1")]
public class KillBoss1Achievement : AchievementDefinition
{
    protected override void Subscribe()
    {
        IsIncremental = false;
        Target = 1;
        Event.BossKilled += OnBossKilled;
    }

    protected override void Unsubscribe()
    {
        Event.BossKilled -= OnBossKilled;
    }

    private void OnBossKilled(int bossIndex)
    {
        if (bossIndex == 0) Unlock();
    }
}