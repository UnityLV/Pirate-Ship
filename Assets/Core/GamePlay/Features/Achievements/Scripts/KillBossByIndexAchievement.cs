using UnityEngine;

[CreateAssetMenu(menuName = "Achievements/Kill Boss By Index")]
public class KillBossByIndexAchievement : AchievementDefinition
{
    [Tooltip("0 = Boss 1, 1 = Boss 2, 2 = Boss 3")]
    public int targetBossIndex;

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
        if (bossIndex == targetBossIndex)
        {
            Unlock();
        }
    }
}
