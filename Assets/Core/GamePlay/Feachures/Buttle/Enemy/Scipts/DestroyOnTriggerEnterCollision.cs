using UnityEngine;

public class DestroyOnTriggerEnterCollision : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Destroy(gameObject);
    }
}