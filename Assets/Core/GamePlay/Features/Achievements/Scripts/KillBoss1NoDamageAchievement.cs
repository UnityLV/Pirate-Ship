using UnityEngine;

/// <summary>
/// unlocks when boss 0 dies without taking damage during that fight
/// </summary>
[CreateAssetMenu(menuName = "Achievements/Kill Boss 1 No Damage")]
public class KillBoss1NoDamageAchievement : AchievementDefinition
{
    // cleared when boss 0 fight starts, flagged on any positive hit
    public static bool hasDamage;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        hasDamage = false;
    }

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
        hasDamage = false;
    }

    private void OnLevelStarted(int levelId)
    {
        if (levelId == 0)
        {
            hasDamage = false;
        }
    }

    private void OnDamageTaken(int amount)
    {
        if (amount > 0)
        {
            hasDamage = true;
        }
    }

    private void OnBossKilled(int bossId)
    {
        if (bossId == 0 && !hasDamage) Unlock();
    }
}