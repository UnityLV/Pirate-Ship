using System;
using System.Collections.Generic;
using UnityEngine;

public class ShipUpgradeSystem : MonoBehaviour
{
    private Dictionary<StatType, IUpgradeApplier> appliers = new();
    

    private void OnEnable()
    {
        userData.Updated += OnUserDataUpdated;
    }

    private void OnDisable()
    {
        userData.Updated -= OnUserDataUpdated;
    }

    private void OnUserDataUpdated()
    {
        foreach ((StatType key, IUpgradeApplier? value) in appliers)
        {
            
        }
    }
}

internal interface IUpgradeApplier
{
    public void Apply(int level);
}
