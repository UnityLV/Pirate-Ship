using UnityEngine;

public class ShipUpgradeLevelsSystem : MonoBehaviour
{
    private void OnEnable()
    {
        GameEventBus.ShipUpgradeAsk += OnShipUpgradeAsk;
    }

    private void OnDisable()
    {
        GameEventBus.ShipUpgradeAsk -= OnShipUpgradeAsk;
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

    private void UpgradeShipLevel()
    {
        ConsumeUserMoney(GetShipUpgradeCost());
        userData.ShipLevel++;
        GameEventBus.UserDataUpdated?.Invoke();
        GameEventBus.ShipUpgraded?.Invoke();
    }
}