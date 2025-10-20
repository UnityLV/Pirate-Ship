using UnityEngine;

[RequireComponent(typeof(Enemy))]
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    public SpriteRenderer spriteToFlip;
    public float speed = 1f;
    public Rigidbody2D rb;

    private void Awake()
    {
        rb ??= GetComponent<Rigidbody2D>();
        spriteToFlip ??= GetComponentInChildren<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        if (player == null)
        {
            return;
        }

        Vector3 direction = (player.position - transform.position).normalized;

        rb.linearVelocity = direction * speed;
        bool faceRight = direction.x > 0;
        float x = Mathf.Abs(spriteToFlip.transform.localScale.x);
        float y = spriteToFlip.transform.localScale.y;
        float z = spriteToFlip.transform.localScale.z;
        
        spriteToFlip.transform.localScale = Vector3.Scale(new Vector3(x,y,z), new Vector3(faceRight ? -1 : 1, 1, 1) ) ;    }
}