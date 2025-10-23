using Core.GamePlay.Features.Tools.Scripts;
using Sirenix.OdinInspector;
using UnityEngine;

public class InstantiatePoolableOnTrigger : MonoBehaviour
{
    public Poolable toSpawn;
    public LayerMask layer = -1;
    public bool disableOnTrigger = true;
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
    }

    private bool MaskAhasB(LayerMask a, int b)
    {
        int value = (a >> b) & 1;
        return value == 1;
    }
}