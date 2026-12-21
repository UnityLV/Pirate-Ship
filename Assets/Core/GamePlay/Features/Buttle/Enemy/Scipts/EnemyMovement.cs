using System;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// chases player with a random offset and two-ray obstacle avoidance
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    public SpriteRenderer spriteToFlip;
    public float speed = 1f;
    public Rigidbody2D rb;
    public CircleCollider2D collider;
    public LayerMask obstacleMask;
    public float angleOffset = 30f;
    public float rayLength = 1.5f;
    // picked per enable so enemies spread out instead of stacking on one point
    private Vector3 moveOffset;
    private void Awake()
    {
        rb ??= GetComponent<Rigidbody2D>();
        spriteToFlip ??= GetComponentInChildren<SpriteRenderer>();
        collider ??= GetComponentInChildren<CircleCollider2D>();
        rayLength += Random.Range(0f, 2f); //randomize obstacle avoidance for beautiful movement
    }

    private void OnEnable()
    {
        moveOffset = Random.insideUnitCircle.normalized * 2;
    }

    private void FixedUpdate()
    {
        if (player == null)
        {
            return;
        }

        Vector3 moveVector = (player.position - transform.position);
        moveVector += moveOffset;
        Move(moveVector);

        FlipSprite(moveVector);
    }

    private void FlipSprite(Vector3 moveVector)
    {
        if (spriteToFlip == null) return;
        bool faceRight = moveVector.x > 0;
        float x = Mathf.Abs(spriteToFlip.transform.localScale.x);
        float y = spriteToFlip.transform.localScale.y;
        float z = spriteToFlip.transform.localScale.z;

        spriteToFlip.transform.localScale = Vector3.Scale(new Vector3(x, y, z), new Vector3(faceRight ? -1 : 1, 1, 1));
    }

    private void Move(Vector3 moveVector)
    {
        Vector2 pos = rb.position;

        Vector2 dir = moveVector.normalized;
        Vector2 leftDir = Quaternion.Euler(0, 0, angleOffset) * dir;
        Vector2 rightDir = Quaternion.Euler(0, 0, -angleOffset) * dir;

        RaycastHit2D hitLeft = Physics2D.Raycast(pos, leftDir, rayLength, obstacleMask);
        RaycastHit2D hitRight = Physics2D.Raycast(pos, rightDir, rayLength, obstacleMask);

        float leftSpace = hitLeft ? hitLeft.distance : rayLength;
        float rightSpace = hitRight ? hitRight.distance : rayLength;
        if ((bool)hitLeft || (bool)hitRight)
        {
            if (leftSpace > rightSpace)
            {
                dir = -Vector2.Perpendicular(hitRight.normal);
            }
            else
            {
                dir = Vector2.Perpendicular(hitLeft.normal);
            }
        }

        rb.linearVelocity = dir * speed;
    }
#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (rb == null)
            return;

        Vector2 pos = Application.isPlaying ? rb.position : (Vector2)transform.position;
        Vector2 direction = (player != null)
            ? ((Vector2)(player.position - transform.position)).normalized
            : transform.right;


        Vector2 leftDir = Quaternion.Euler(0, 0, angleOffset) * direction;
        Vector2 rightDir = Quaternion.Euler(0, 0, -angleOffset) * direction;
        // Основной луч – проверяет движение "в стену"


        RaycastHit2D hitLeft = Physics2D.Raycast(pos, leftDir, rayLength, obstacleMask);
        RaycastHit2D hitRight = Physics2D.Raycast(pos, rightDir, rayLength, obstacleMask);


        // Луч влево
        Gizmos.color = hitLeft ? Color.yellow : Color.white;
        Gizmos.DrawRay(pos, hitLeft ? hitLeft.distance * leftDir : leftDir * rayLength);

        // Луч вправо
        Gizmos.color = hitRight ? Color.cyan : Color.white;
        Gizmos.DrawRay(pos, hitRight ? rightDir * hitRight.distance : rightDir * rayLength);

        Gizmos.color = Color.blue;
        Gizmos.DrawRay(pos, rb.linearVelocity);

        // Направление движения (скорость)
        if (Application.isPlaying)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawRay(pos, rb.linearVelocity.normalized * 0.5f);
        }

        // Визуализация области обнаружения (примерно радиус коллайдера)
        Gizmos.color = new Color(1f, 1f, 1f, 0.3f);
        Gizmos.DrawWireSphere(pos, 0.3f);
    }
#endif
}