using UnityEngine;

[CreateAssetMenu(menuName = "Achievements/Kill Boss 1 No Damage")]
public class KillBoss1NoDamageAchievement : AchievementDefinition
{
    public static bool hasDamage;
    protected override void Subscribe()
    {
        IsIncremental = false;
        Target = 1;
        Event.BossBattleStarted += OnLevelStarted;
        Event.PlayerDamageTaken += OnDamageTaken;
        Event.BossKilled += OnBossKilled;
    }

    protected override void Unsubscribe()
    {
        Event.BossBattleStarted -= OnLevelStarted;
        Event.PlayerDamageTaken -= OnDamageTaken;
        Event.BossKilled -= OnBossKilled;
    }

    private void OnLevelStarted(int levelId)
    {
        hasDamage = false;
    }

    private void OnDamageTaken(int amount)
    {
        hasDamage = true;
    }

    private void OnBossKilled(int bossId)
    {
        if (bossId == 1 && hasDamage) Unlock();
    }
}