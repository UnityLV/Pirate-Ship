using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.Events;

public class AnimateAndDestroyOnDead : MonoBehaviour, IDeadCallbackReceiver
{
    public float delayBeforeDestroy;
    public UnityEvent play;
    public GameObject toInstantiate;

    public void OnDead()
    {
        GetComponentsInChildren<Shooting>().ForEach(c => c.enabled = false);
        GetComponentsInChildren<EnemyMovement>().ForEach(c => c.enabled = false);
        GetComponentsInChildren<Health>().ForEach(c => c.enabled = false);
        GetComponentsInChildren<Rigidbody2D>().ForEach(c => c.Sleep());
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