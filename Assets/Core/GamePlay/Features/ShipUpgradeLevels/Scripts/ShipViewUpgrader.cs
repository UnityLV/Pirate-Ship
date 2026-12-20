using System.Security.Cryptography;
using Core.GamePlay.Features.Tools.Scripts;
using NaughtyAttributes;
using UnityEngine;

public class ShipViewUpgrader : MonoBehaviour
{
    public ShipView level1View;
    public ShipView level2View;
    public ShipView level3View;


    [Button]
    public void CreateShipWithLevel(int newLevel)
    {
        var currentShip = player.GetComponentInChildren<ShipView>();
        if (currentShip != null)
        {
            currentShip.transform.SetParent(null);
            currentShip.Disable();
            Destroy(currentShip.gameObject);
        }

        var shipView = CreateShipView(newLevel);
        shipView.transform.localPosition = Vector3.zero;
    }

    private ShipView CreateShipView(int newLevel)
    {
        if (newLevel == 1)
        {
            return Instantiate(level1View, player);
        }

        if (newLevel == 2)
        {
            return Instantiate(level2View, player);
        }

        if (newLevel == 3)
        {
            return Instantiate(level3View, player);
        }

        return Instantiate(level3View, player);
    }
}