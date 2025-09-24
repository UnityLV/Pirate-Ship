using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class EnemyVisibleCheck : MonoBehaviour
{
    private void OnBecameVisible()
    {
        Enemy enemy = GetComponentInParent<Enemy>();
        if (enemy == null)
        {
            return;
        }

        enemy.isVisible = true;
    }

    private void OnBecameInvisible()
    {
        Enemy enemy = GetComponentInParent<Enemy>();
        if (enemy == null)
        {
            return;
        }

        enemy.isVisible = false;
    }
}