using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class VisibleCheck : MonoBehaviour
{
    public bool isVisible;
    private void OnBecameVisible()
    {
        Enemy enemy = GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            enemy.isVisible = true;
        }

        isVisible = true;
    }

    private void OnBecameInvisible()
    {
        Enemy enemy = GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            enemy.isVisible = false;
        }

        isVisible = false;
    }
}