using System.Collections.Generic;
using UnityEngine;

//upgrade ship from Items stats
public class ShipUpgradeSystem : MonoBehaviour
{
    private readonly Dictionary<StatType, IUpgradeApplier> appliers = new()
    {
        [StatType.Damage] = new DamageUpgradeApplier(),
        [StatType.FireRate] = new FireRateUpgradeApplier(),
        [StatType.Speed] = new SpeedUpgradeApplier(),
        [StatType.Looting] = new LootingUpgradeApplier(),
        [StatType.Magnet] = new MagnetUpgradeApplier(),
    };

    private void OnEnable()
    {
        TriggerUpgradeAppliers();
        GameEventBus.UserDataUpdated += TriggerUpgradeAppliers;
    }

    private void OnDisable()
    {
        GameEventBus.UserDataUpdated -= TriggerUpgradeAppliers;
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

internal class MagnetUpgradeApplier : IUpgradeApplier
{
    public void Apply(int level)
    {
        //set magnet level
        Debug.Log($"Magnet level set to {level}");
        coinMagnet.Radius = 15 + ((level - 1) * 1);
        coinMagnet.force = 6 + ((level - 1) * 2);
    }
}

internal class LootingUpgradeApplier : IUpgradeApplier
{
    public void Apply(int level)
    {
        //set looting level
        Debug.Log($"Looting level set to {level}");
        CoinDropOnDeath.extraCoins = (level - 1) * 2;
    }
}

internal class SpeedUpgradeApplier : IUpgradeApplier
{
    public void Apply(int level)
    {
        //set speed level
        Debug.Log($"Speed level set to {level}");
        playerMovement.ExtraSpeed = (level - 1) * 1f;
    }
}

internal interface IUpgradeApplier
{
    //starts from level 1
    public void Apply(int level);
}

public class DamageUpgradeApplier : IUpgradeApplier
{
    public void Apply(int level)
    {
        //GiveDamageOnTrigger.playerDamageIncrement = (level - 1) * 2;
        playerCanonLevelSystem.SetLevel(level);
    }
}

public class FireRateUpgradeApplier : IUpgradeApplier
{
    public void Apply(int level)
    {
        //set fire rate level
        Debug.Log($"Fire rate level set to {level}");
        playerShootingSystem.ExtraFireRate = (level - 1) * 0.2f;
    }
}