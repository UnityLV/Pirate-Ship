using UnityEngine;

public class DestroyOnTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.transform == player)
        {
            if (TryGetComponent(out CoinDropSource dropSource))
            {
                dropSource.toDrop = 0;
            }
        }
  
        Destroy(gameObject);
    }
}