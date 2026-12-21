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
        Event.UserDataUpdated += TriggerUpgradeAppliers;
    }

    private void OnDisable()
    {
        Event.UserDataUpdated -= TriggerUpgradeAppliers;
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
        // Base pull force > 0 so Lv.1 coins actually attract when sailing close
        Debug.Log($"Magnet level set to {level}");
        coinMagnet.Radius = 4 + ((level - 1) * 2);
        coinMagnet.force = 2.5f + ((level - 1) * 3f);
    }
}

internal class LootingUpgradeApplier : IUpgradeApplier
{
    public void Apply(int level)
    {
        // Proportional multiplier so chests & bosses scale meaningfully alongside flat bonus
        Debug.Log($"Looting level set to {level}");
        CoinDropSource.extraCoins = Mathf.Max(0, level - 1);
        CoinDropSource.lootMultiplier = 1f + (0.25f * Mathf.Max(0, level - 1));
    }
}

internal class SpeedUpgradeApplier : IUpgradeApplier
{
    public void Apply(int level)
    {
        //set speed level
        Debug.Log($"Speed level set to {level}");
        playerMovement.ExtraSpeed =  (level - 1) * 3f;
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