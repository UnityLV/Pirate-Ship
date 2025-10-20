using Ami.BroAudio;
using Sirenix.OdinInspector;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public Poolable toUiMovePrefab;
    public Rigidbody2D rb;
    public SoundID coinPickupSound;

    [Button]
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null)//from button
        {
            other = player.GetComponent<Collider2D>();
        }
        
        if (other.gameObject != player.gameObject)
        {
            return;
        }

        toUiMovePrefab.InstantiateFromPool(transform.position);
        AddUserMoney(cost);
        gameObject.SetActive(false);
        BroAudio.Play(coinPickupSound, transform.position);
    }

    [HideInInspector] public int cost; //set when dropped
    [HideInInspector] public Vector3 magnetLinesStickForce;
}