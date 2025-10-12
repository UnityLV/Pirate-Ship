using UnityEngine;

public class EnemyBall : MonoBehaviour
{
    public Vector2 velocity;
    public Rigidbody2D rb;
    private void FixedUpdate()
    {
        rb.MovePosition(rb.position += (velocity * Time.fixedDeltaTime));
    }
}