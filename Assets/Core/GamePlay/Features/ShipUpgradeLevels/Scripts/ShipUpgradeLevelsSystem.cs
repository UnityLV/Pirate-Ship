using System;
using NaughtyAttributes;
using UnityEngine;


/// <summary>
/// handles ship level upgrades: spends coins, grows Equipped slots to match ShipLevel and swaps ship view
/// </summary>
public class ShipUpgradeLevelsSystem : MonoBehaviour
{
    private void OnEnable()
    {
        Event.ShipUpgradeAsk += OnShipUpgradeAsk;
    }

    private void OnDisable()
    {
        Event.ShipUpgradeAsk -= OnShipUpgradeAsk;
    }

    private void OnShipUpgradeAsk()
    {
        if (UserCanByShipUpgrade() == false)
        {
            popUp.Show(new($"You need more money for an upgrade", "Hmmmm..."));
            return;
        }

        UpgradeShipLevel();
    }

    [Button]
    private void UpgradeShipLevel()
    {
        if (userData.ShipLevel == UserData.ShipMaxLevel)
        {
            Debug.LogWarning("Ship is already max level");
            return;
        }

        ConsumeUserMoney(GetShipUpgradeCost());
        userData.ShipLevel++;
        Array.Resize(ref userData.Equipped, userData.ShipLevel);

        if (playerHelath != null)
        {
            playerHelath.IncreaseMaxHealth(1, healDelta: true);
        }

        shipViewSpawner.CreateShipWithLevel(userData.ShipLevel);

        player.GetComponentInChildren<Slots>().DrawModules();
        player.GetComponentInChildren<WorldDragElementProvider>().EnableDrag();
 

        Event.UserDataUpdated?.Invoke();
        Event.ShipUpgraded?.Invoke();
    }
}