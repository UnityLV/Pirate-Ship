using Ami.BroAudio;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public Rigidbody2D rb;
    public SoundID coinPickupSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject != player.gameObject)
        {
            return;
        }

        AddUserMoney(cost);
        gameObject.SetActive(false);
        BroAudio.Play(coinPickupSound, transform.position);
    }

    [HideInInspector] public int cost; //set when dropped
    [HideInInspector] public Vector3 magnetLinesStickForce;
}