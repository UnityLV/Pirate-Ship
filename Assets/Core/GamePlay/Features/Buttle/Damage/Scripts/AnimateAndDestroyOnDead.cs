using UnityEngine;
using UnityEngine.Events;

public class AnimateAndDestroyOnDead : MonoBehaviour, IDeadCallbackReceiver
{
    public float delayBeforeDestroy;
    public UnityEvent play;
    public GameObject toInstantiate;

    public void OnDead()
    {
        foreach (var c in GetComponentsInChildren<Shooting>()) c.enabled = false;
        foreach (var c in GetComponentsInChildren<EnemyMovement>()) c.enabled = false;
        foreach (var c in GetComponentsInChildren<Health>()) c.enabled = false;
        foreach (var c in GetComponentsInChildren<Rigidbody2D>()) c.Sleep();
        play.Invoke();
        Destroy(gameObject, delayBeforeDestroy);
        Instantiate(toInstantiate, transform.position, Quaternion.identity);
    }
}


public class AnimateTakeDamage : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    
    public void Animate()
    {
        
        
    }
}