using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "CoinDropConfig", menuName = "Configs/CoinDropConfig")]
public class CoinDropConfig : ScriptableObject
{
   [SerializeField] private CoinConfig[] coins;
    
    private readonly Dictionary<int, CoinConfig> coinMap = new();

    private void OnValidate()
    {
        coinMap.Clear();
    }

    public CoinConfig GetMaxCost(int leftToDrop)
    {
        if (coins == null || coins.Length == 0)
        {
            Debug.LogError($"{nameof(CoinDropConfig)}: coins array is empty.", this);
            return null;
        }

        if (coinMap.TryGetValue(leftToDrop, out CoinConfig? maxCost) && maxCost != null)
        {
            return maxCost;
        }

        maxCost = coins.Where(c => c != null && c.cost > 0 && c.cost <= leftToDrop)
            .OrderByDescending(c => c.cost)
            .FirstOrDefault();
        if (maxCost == null)
        {
            Debug.LogError("No coin can be dropped for the remaining amount: " + leftToDrop);
            return coins[0];
        }

        coinMap[leftToDrop] = maxCost;
        return maxCost;
    }
}