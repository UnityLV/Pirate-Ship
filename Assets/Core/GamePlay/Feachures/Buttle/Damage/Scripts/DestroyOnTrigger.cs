using UnityEngine;

public class DestroyOnTrigger : MonoBehaviour
{
    public LayerMask layer = -1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (MaskAhasB(layer,other.gameObject.layer) == false)
        {
            return;
        }

        if (other.gameObject.transform == player)
        {
            if (TryGetComponent(out CoinDropSource dropSource))
            {
                dropSource.toDrop = 0;
            }
        }

        Destroy(gameObject);
    }

    private bool MaskAhasB(LayerMask a, int b)
    {
        int value = (a >> b) & 1;
        return value == 1;
    }
}