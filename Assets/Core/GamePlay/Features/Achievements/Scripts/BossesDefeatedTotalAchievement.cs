using UnityEngine;

/// <summary>
/// Unlocks when total lifetime bosses defeated reaches Target.
/// </summary>
[CreateAssetMenu(menuName = "Achievements/Bosses Defeated Total")]
public class BossesDefeatedTotalAchievement : AchievementDefinition
{
    protected override void Subscribe()
    {
        IsIncremental = true;
        if (Target <= 0) Target = 5;
        Event.BossKilled += OnBossKilled;
    }

    protected override void Unsubscribe()
    {
        Event.BossKilled -= OnBossKilled;
    }

    private void OnBossKilled(int _)
    {
        AddProgress(1);
    }
}
