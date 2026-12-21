using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;

/// <summary>
/// Moves a player projectile along a quadratic Bezier arc in Update with zero-Rigidbody2D,
/// zero-Collider2D, zero-GC OverlapCircle hit detection against trigger colliders on the Enemy layer.
/// </summary>
public class BallMovement : MonoBehaviour
{
    private const int EnemyLayerMask = 1 << 7; // Enemy layer (includes Bosses and GoldChest)
    private static readonly Collider2D[] HitBuffer = new Collider2D[8];
    private static readonly ContactFilter2D EnemyFilter = CreateEnemyFilter();

    private static ContactFilter2D CreateEnemyFilter()
    {
        var filter = new ContactFilter2D
        {
            useTriggers = true
        };
        filter.SetLayerMask(EnemyLayerMask);
        return filter;
    }

    [SerializeField] private int damageAmount = 10;
    [SerializeField] private bool applyPlayerDamageIncrement = true;
    [SerializeField] private float hitRadius = 0.55f;

    // Kept optional only for backward compatibility with un-stripped prefabs
    public Rigidbody2D rb;

    private Vector2 startPos, endPos, controlPoint;
    private float totalLength = 1f;
    private float travelled;
    public float moveSpeed = 25f;
    private float offsetY;
    private int resolvedDamage;
    private bool pendingDisable;
    private bool initialized;

    private void Awake()
    {
        // Bake legacy component settings once if still present on a prefab
        if (TryGetComponent(out GiveDamageOnTrigger gdt))
        {
            damageAmount = gdt.damageAmount;
            applyPlayerDamageIncrement = gdt.applyPlayerDamageIncrement;
        }
        resolvedDamage = applyPlayerDamageIncrement
            ? damageAmount + GiveDamageOnTrigger.playerDamageIncrement
            : damageAmount;
        initialized = true;
    }

    private void OnValidate()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 from, Vector2 to, float height, float speed, float offsetY)
    {
        if (!initialized) Awake();
        resolvedDamage = applyPlayerDamageIncrement
            ? damageAmount + GiveDamageOnTrigger.playerDamageIncrement
            : damageAmount;
        startPos = from;
        endPos = to;
        controlPoint = (from + to) * 0.5f + Vector2.up * height;
        moveSpeed = speed;
        travelled = 0f;
        totalLength = Mathf.Max(0.001f, GetArcLength(16));
        this.offsetY = offsetY;
        pendingDisable = false;
        transform.position = new Vector3(from.x, from.y, transform.position.z);
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        if (pendingDisable)
        {
            this.Disable();
            return;
        }

        travelled += moveSpeed * dt;
        float t = Mathf.Clamp01(travelled / totalLength);

        Vector2 bezierPos = GetBezier(t);
        Vector2 tangent = GetBezierTangent(t);
        float tLenSq = tangent.sqrMagnitude;
        Vector2 targetPos = bezierPos;
        if (tLenSq > 0.000001f)
        {
            float invLen = 1f / Mathf.Sqrt(tLenSq);
            Vector2 tNorm = tangent * invLen;
            Vector2 perp = new Vector2(-tNorm.y, tNorm.x);
            targetPos = bezierPos + perp * offsetY;
            if (t < 1f)
            {
                float angle = Mathf.Atan2(tNorm.y, tNorm.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }
        }

        transform.position = new Vector3(targetPos.x, targetPos.y, transform.position.z);

        // Zero-GC circle overlap against Enemy layer (covers regular enemies, bosses, and GoldChest)
        int hits = Physics2D.OverlapCircle(targetPos, hitRadius, EnemyFilter, HitBuffer);
        for (int i = 0; i < hits; i++)
        {
            Collider2D col = HitBuffer[i];
            if (col == null) continue;
            if (col.TryGetComponent(out Health health) && health.enabled)
            {
                health.TakeDamage(resolvedDamage);
                this.Disable();
                return;
            }
        }

        if (t >= 1f)
        {
            pendingDisable = true;
        }
    }

    private Vector2 GetBezier(float t)
    {
        float u = 1f - t;
        return u * u * startPos
               + 2f * u * t * controlPoint
               + t * t * endPos;
    }

    private Vector2 GetBezierTangent(float t)
    {
        return 2f * (1f - t) * (controlPoint - startPos)
               + 2f * t * (endPos - controlPoint);
    }

    private float GetArcLength(int samples)
    {
        float length = 0f;
        Vector2 prev = startPos;
        for (int i = 1; i <= samples; i++)
        {
            float t = (float)i / samples;
            Vector2 p = GetBezier(t);
            length += (p - prev).magnitude;
            prev = p;
        }

        return length;
    }
}
