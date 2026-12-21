using UnityEngine;

/// <summary>
/// Unlocks when the player holds at least Target cash during a single run.
/// </summary>
[CreateAssetMenu(menuName = "Achievements/Run Cash Threshold")]
public class RunCashAchievement : AchievementDefinition
{
    protected override void Subscribe()
    {
        IsIncremental = false;
        if (Target <= 0) Target = 500;
        Event.UserMoneyUpdated += OnMoneyUpdated;
    }

    protected override void Unsubscribe()
    {
        Event.UserMoneyUpdated -= OnMoneyUpdated;
    }

    private void OnMoneyUpdated()
    {
        if (userData != null && userData.runCoinsEarned >= Target)
        {
            Unlock();
        }
    }
}
