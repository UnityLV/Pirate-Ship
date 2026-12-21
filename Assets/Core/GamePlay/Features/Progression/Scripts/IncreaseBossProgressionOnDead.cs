using UnityEngine;

public class IncreaseBossProgressionOnDead : MonoBehaviour, IDeadCallbackReceiver
{
    public void OnDead()
    {
        // Stock progression is handled centrally by WinBossBattleState for all bosses.
    }

    public static bool HasNewlyUnlockedShopItem(int previousLevel, int newLevel)
    {
        if (itemsInventory == null || itemsInventory.Items == null)
        {
            return newLevel > previousLevel;
        }

        foreach (var item in itemsInventory.Items)
        {
            if (item != null && item.UnlockLevel > previousLevel && item.UnlockLevel <= newLevel)
            {
                return true;
            }
        }
        return false;
    }
}