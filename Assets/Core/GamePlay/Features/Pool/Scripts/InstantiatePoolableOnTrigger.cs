using Core.GamePlay.Features.Tools.Scripts;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// spawns a pooled prefab on matching layer trigger enter and optionally disables itself
/// </summary>
public class InstantiatePoolableOnTrigger : MonoBehaviour
{
    public Poolable toSpawn;
    public LayerMask layer = -1;
    public bool disableOnTrigger = true;
    public UnityEvent onActivated;
    [Button]
    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null)//for calls from editor
        {
            other = player.GetComponent<Collider2D>(); 
        }

        if (MaskAhasB(layer, other.gameObject.layer) == false)
        {
            return;
        }

        toSpawn.InstantiateFromPool(transform.position);
        if (disableOnTrigger)
        {
            this.Disable();
        }
        onActivated.Invoke();
    }

    private bool MaskAhasB(LayerMask a, int b)
    {
        int value = (a >> b) & 1;
        return value == 1;
    }
}