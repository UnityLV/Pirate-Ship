using UnityEngine;

public class DisableOnTrigger : MonoBehaviour
{
    public LayerMask layer = -1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (MaskAhasB(layer,other.gameObject.layer) == false)
        {
            return;
        }
        Debug.Log("DISABLE " + gameObject.name);
        gameObject.SetActive(false);
    }

    private bool MaskAhasB(LayerMask a, int b)
    {
        return ((a >> b) & 1) == 1;
    }
}