using UnityEngine;

[CreateAssetMenu(menuName = "Achievements/Kill Enemies Count")]
public class KillEnemiesCountAchievement : AchievementDefinition
{
    protected override void Subscribe()
    {
        IsIncremental = true;
        if (Target <= 0) Target = 100;
        Event.EnemyKilled += OnEnemyKilled;
    }

    protected override void Unsubscribe()
    {
        Event.EnemyKilled -= OnEnemyKilled;
    }

    private void OnEnemyKilled()
    {
        AddProgress(1);
    }
}
