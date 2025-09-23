using UnityEngine;

[RequireComponent(typeof(Enemy))]
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyRotation : MonoBehaviour
{
    public Transform sprite;

    private void FixedUpdate()
    {
        if (Linker.player == null)
        {
            return;
        }

        Vector3 direction = (Linker.player.position - transform.position).normalized;
        bool faceRight = direction.x > 0;
        sprite.localScale = new Vector3(faceRight ? 1 : -1, faceRight ? 1 : -1, 1);
    }
}