using System;
using Sirenix.OdinInspector;
using UnityEngine;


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
            popUp.Show(new($"You need move money for an upgrade", "Hmmmm..."));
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

        shipViewSpawner.CreateShipWithLevel(userData.ShipLevel);

        player.GetComponentInChildren<Slots>().DrawModules();
        player.GetComponentInChildren<WorldDragElementProvider>().EnableDrag();
 

        Event.UserDataUpdated?.Invoke();
        Event.ShipUpgraded?.Invoke();
    }
}