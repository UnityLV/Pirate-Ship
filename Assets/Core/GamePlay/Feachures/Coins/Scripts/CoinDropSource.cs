using System;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class CoinDropSource : MonoBehaviour
{
    public int toDrop;
    public CoinConfig[] coins;

    private void OnDestroy()
    {
        int leftToDrop = toDrop;
        while (leftToDrop > 0)
        {
            CoinConfig maxCost = coins.OrderByDescending(c => c.cost).FirstOrDefault(c => c.cost <= leftToDrop);
            if (maxCost == null)
            {
                Debug.LogError("No coin can be dropped for the remaining amount: " + leftToDrop);
                break;
            }

            var coin = Instantiate(maxCost.prefab, transform.position, Quaternion.identity);
            leftToDrop -= maxCost.cost;
            
            coin.GetComponent<Rigidbody2D>().AddForce(Random.insideUnitCircle * 9, ForceMode2D.Impulse);
        }
    }
}