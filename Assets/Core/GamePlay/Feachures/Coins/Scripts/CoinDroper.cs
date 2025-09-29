using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class CoinDroper : MonoBehaviour
{
    public int toDrop;
    public CoinConfig[] coins;

    public void Drop()
    {
        int leftToDrop = toDrop;
        int iteration = 0;
        while (leftToDrop > 0)
        {
            if (iteration++ > 9999)
            {
                Debug.LogError("Infinite loop, safe exit");
                return;
            }
            
            CoinConfig? maxCost = coins.OrderByDescending(c => c.cost).FirstOrDefault(c => c.cost <= leftToDrop);
            if (maxCost == null)
            {
                Debug.LogError("No coin can be dropped for the remaining amount: " + leftToDrop);
                break;
            }

            Coin? coin = Instantiate(maxCost.prefab, transform.position, Quaternion.identity);
            coin.cost = maxCost.cost;
            leftToDrop -= maxCost.cost;
            
            coin.GetComponent<Rigidbody2D>().AddForce(Random.insideUnitCircle * 9, ForceMode2D.Impulse);
        }
    }
}