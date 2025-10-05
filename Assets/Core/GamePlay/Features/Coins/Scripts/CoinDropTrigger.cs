using UnityEngine;

public class CoinDropTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out CoinDropOnDeath course))
        {
            course.Drop();
        }
    }
}