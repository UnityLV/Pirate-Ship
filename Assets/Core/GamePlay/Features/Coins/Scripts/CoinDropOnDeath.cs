using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;


public class CoinDropOnDeath : MonoBehaviour , IDeadCallback
{
    public int toDrop;
    public CoinDropConfig config;

    public static int extraCoins = 0; //from upgrades
    
    public void Drop()
    {
        int leftToDrop = toDrop + extraCoins;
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

            Coin? coin = maxCost.prefab.GetFromPool(transform.position).GetComponentCached<Coin>();
            coin.cost = maxCost.cost;
            leftToDrop -= maxCost.cost;

            coin.GetComponent<Rigidbody2D>().AddForce(Random.insideUnitCircle * 9, ForceMode2D.Impulse);
        }
    }

    public void OnDead()
    {
        Drop();
    }
}