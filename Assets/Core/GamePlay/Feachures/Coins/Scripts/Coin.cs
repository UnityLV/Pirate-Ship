using UnityEngine;

public class Coin : MonoBehaviour
{
    [HideInInspector] public int cost;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject != player.gameObject)
        {
            return;
        }

        userData.coins += cost;
        Destroy(gameObject);
    }

    [HideInInspector] public Vector3 magnetLinesStickForce;
}