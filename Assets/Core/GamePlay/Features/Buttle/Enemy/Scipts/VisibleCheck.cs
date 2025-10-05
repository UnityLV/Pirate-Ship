using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class VisibleCheck : MonoBehaviour
{
    public bool isVisible;

    private void OnBecameVisible()
    {
        isVisible = true;
    }

    private void OnBecameInvisible()
    {
        isVisible = false;
    }
}