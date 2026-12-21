using UnityEngine;

/// <summary>
/// Unlocks when a specific boss index is defeated without taking damage during that fight.
/// </summary>
[CreateAssetMenu(menuName = "Achievements/Kill Boss By Index No Damage")]
public class KillBossByIndexNoDamageAchievement : AchievementDefinition
{
    [Tooltip("0 = Boss 1, 1 = Boss 2, 2 = Boss 3")]
    public int targetBossIndex;

    private bool tookDamageInFight;
    private bool trackingFight;

    protected override void Subscribe()
    {
        IsIncremental = false;
        Target = 1;
        tookDamageInFight = false;
        trackingFight = false;
        Event.BossBattleStarted += OnBossStarted;
        Event.PlayerDamageTaken += OnDamageTaken;
        Event.BossKilled += OnBossKilled;
    }

    protected override void Unsubscribe()
    {
        Event.BossBattleStarted -= OnBossStarted;
        Event.PlayerDamageTaken -= OnDamageTaken;
        Event.BossKilled -= OnBossKilled;
        tookDamageInFight = false;
        trackingFight = false;
    }

    private void OnBossStarted(int bossIndex)
    {
        trackingFight = bossIndex == targetBossIndex;
        if (trackingFight)
        {
            tookDamageInFight = false;
        }
    }

    private void OnDamageTaken(int amount)
    {
        if (trackingFight && amount > 0)
        {
            tookDamageInFight = true;
        }
    }

    private void OnBossKilled(int bossIndex)
    {
        if (bossIndex == targetBossIndex && trackingFight && !tookDamageInFight)
        {
            Unlock();
        }
        if (bossIndex == targetBossIndex)
        {
            trackingFight = false;
        }
    }
}
