using UnityEngine;

public class Coin : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject != player.gameObject)
        {
            return;
        }
        
        AddUserMoney(cost);
        Destroy(gameObject);
    }

    [HideInInspector] public int cost;//set when dropped
    [HideInInspector] public Vector3 magnetLinesStickForce;
}