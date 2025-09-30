using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "CoinDropConfig", menuName = "Configs/CoinDropConfig")]
public class CoinDropConfig : ScriptableObject
{
   [SerializeField] private CoinConfig[] coins;
    
    private readonly Dictionary<int, CoinConfig> coinMap = new();

    public CoinConfig GetMaxCost(int leftToDrop)
    {
        if (coinMap.TryGetValue(leftToDrop, out CoinConfig? maxCost))
        {
            return maxCost;
        }

        maxCost = coins.OrderByDescending(c => c.cost).FirstOrDefault(c => c.cost <= leftToDrop);
        if (maxCost == null)
        {
            Debug.LogError("No coin can be dropped for the remaining amount: " + leftToDrop);
            return coins[0];
        }

        coinMap[leftToDrop] = maxCost;
        return maxCost;
    }
}