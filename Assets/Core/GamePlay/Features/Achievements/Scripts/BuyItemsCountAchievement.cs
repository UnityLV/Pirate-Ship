using UnityEngine;

[CreateAssetMenu(menuName = "Achievements/Buy Items Count")]
public class BuyItemsCountAchievement : AchievementDefinition
{
    protected override void Subscribe()
    {
        IsIncremental = true;
        if (Target <= 0) Target = 10;
        Event.ItemBought += OnItemBought;
    }

    protected override void Unsubscribe()
    {
        Event.ItemBought -= OnItemBought;
    }

    private void OnItemBought(int itemId)
    {
        AddProgress(1);
    }
}
