using System;
using System.Collections.Generic;
using UnityEngine;

public class ShipUpgradeSystem : MonoBehaviour
{
    private readonly Dictionary<StatType, IUpgradeApplier> appliers = new()
    {
        [StatType.Damage] = new DamageUpgradeApplier(),
    };

    private void OnEnable()
    {
        userData.Updated += TriggerUpgradeAppliers;
    }

    private void OnDisable()
    {
        userData.Updated -= TriggerUpgradeAppliers;
    }

    private void TriggerUpgradeAppliers()
    {
        Dictionary<StatType, int> playerStats = CalculateStatsLevels();
        foreach ((StatType key, IUpgradeApplier? value) in appliers)
        {
            value?.Apply(playerStats[key]);
        }
    }
}

public class DamageUpgradeApplier : IUpgradeApplier
{
    public void Apply(int level)
    {
        //set damage level
    }
}

internal interface IUpgradeApplier
{
    public void Apply(int level);
}
