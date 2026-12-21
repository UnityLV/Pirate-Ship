using UnityEngine;

[CreateAssetMenu(menuName = "Achievements/Ship Max Level")]
public class ShipMaxLevelAchievement : AchievementDefinition
{
    protected override void Subscribe()
    {
        IsIncremental = false;
        Target = 1;
        Event.ShipUpgraded += OnShipUpgraded;
    }

    protected override void Unsubscribe()
    {
        Event.ShipUpgraded -= OnShipUpgraded;
    }

    private void OnShipUpgraded()
    {
        if (userData != null && userData.ShipLevel >= UserData.ShipMaxLevel)
        {
            Unlock();
        }
    }
}
