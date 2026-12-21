using UnityEngine;

/// <summary>
/// flips sprite horizontally to face the player
/// </summary>
[RequireComponent(typeof(Enemy))]
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyRotation : MonoBehaviour
{
    public Transform sprite;

    private void FixedUpdate()
    {
        if (Linker.player == null || sprite == null)
        {
            return;
        }

        float dx = Linker.player.position.x - transform.position.x;
        bool faceRight = dx > 0;
        Vector3 scale = sprite.localScale;
        sprite.localScale = new Vector3(Mathf.Abs(scale.x) * (faceRight ? 1 : -1), scale.y, scale.z);
    }
}