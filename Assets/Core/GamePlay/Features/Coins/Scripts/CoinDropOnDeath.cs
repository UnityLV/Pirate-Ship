using Cysharp.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;


public class CoinDropOnDeath : MonoBehaviour, IDeadCallback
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

            Coin? coin = maxCost.prefab.InstantiateFromPool(transform.position).GetComponentCached<Coin>();
            coin.cost = maxCost.cost;
            leftToDrop -= maxCost.cost;

            SetKinematic(coin.rb);
            coin.rb.AddForce(Random.insideUnitCircle * 9, ForceMode2D.Impulse);
        }
    }

    private async void SetKinematic(Rigidbody2D rb)
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
        await UniTask.WaitForSeconds(2f);
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

public void OnDead()
    {
        Drop();
    }
}