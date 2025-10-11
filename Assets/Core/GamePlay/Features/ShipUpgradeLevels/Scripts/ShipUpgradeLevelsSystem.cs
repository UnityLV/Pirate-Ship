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

    private void UpgradeShipLevel()
    {
        ConsumeUserMoney(GetShipUpgradeCost());
        userData.ShipLevel++;
        Event.UserDataUpdated?.Invoke();
        Event.ShipUpgraded?.Invoke();
    }
}