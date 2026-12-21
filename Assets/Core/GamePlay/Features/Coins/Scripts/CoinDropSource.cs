using Cysharp.Threading.Tasks;
using UnityEngine;

/// <summary>
/// splits total gold into the biggest available coin prefabs and scatters them
/// </summary>
public class CoinDropSource : MonoBehaviour
{
    public int toDrop;
    public CoinDropConfig config;

    public static int extraCoins = 0; //from upgrades
    public static float lootMultiplier = 1f; //from upgrades

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        extraCoins = 0;
        lootMultiplier = 1f;
    }

    public void Drop()
    {
        int baseAmount = Mathf.Max(0, toDrop + extraCoins);
        int leftToDrop = Mathf.RoundToInt(baseAmount * Mathf.Max(1f, lootMultiplier));
        int iteration = 0;
        while (leftToDrop > 0)
        {
            if (iteration++ > 9999)
            {
                Debug.LogError("Infinite loop, safe exit");
                return;
            }

            CoinConfig? maxCost = config.GetMaxCost(leftToDrop);
            if (maxCost == null)
            {
                Debug.LogError("No coin can be dropped for the remaining amount: " + leftToDrop);
                break;
            }

            Coin? coin = maxCost.prefab.InstantiateFromPool(transform.position).GetComponentCached<Coin>();
            coin.cost = maxCost.cost;
            leftToDrop -= maxCost.cost;

            coin.rb.AddForce(Random.insideUnitCircle * 9, ForceMode2D.Impulse);
        }
    }

}