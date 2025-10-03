using UnityEngine;

[CreateAssetMenu(menuName = "Achievements/Kill Boss 1 No Damage")]
public class KillBoss1NoDamageAchievement : AchievementDefinition
{
    public static bool hasDamage;
    protected override void Subscribe()
    {
        IsIncremental = false;
        Target = 1;
        GameEventBus.OnBossButtleStarted += OnLevelStarted;
        GameEventBus.OnPlayerDamageTaken += OnDamageTaken;
        GameEventBus.OnBossKilled += OnBossKilled;
    }

    protected override void Unsubscribe()
    {
        GameEventBus.OnBossButtleStarted -= OnLevelStarted;
        GameEventBus.OnPlayerDamageTaken -= OnDamageTaken;
        GameEventBus.OnBossKilled -= OnBossKilled;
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