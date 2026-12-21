using UnityEngine;

/// <summary>
/// Simple static facade over EnemyBulletSystem for firing identical enemy projectiles
/// and bullet-hell patterns in 1 line with zero GC and zero GameObject overhead.
/// </summary>
public static class EnemyBullets
{
    public static int ActiveCount => EnemyBulletSystem.ActiveCount;
    public static int Capacity => EnemyBulletSystem.Capacity;

    public static void Clear() => EnemyBulletSystem.ClearAll();

    public static void SetSprite(Sprite sprite, Color? color = null)
        => EnemyBulletSystem.SetBulletSprite(sprite, color);

    public static void ConfigureShared(float hitRadius, int damage)
        => EnemyBulletSystem.ConfigureSharedGameplay(hitRadius, damage);

    /// <summary>
    /// Fires a single enemy bullet along velocity.
    /// </summary>
    public static void Fire(Vector2 origin, Vector2 velocity, int damage = 1, float spawnTimeOffset = 0f)
    {
        EnemyBulletSystem.BeginBatch();
        EnemyBulletSystem.AddToBatch(origin.x, origin.y, velocity.x, velocity.y, damage, spawnTimeOffset);
    }

    /// <summary>
    /// Fires a symmetric fan of bullets centered around direction.
    /// </summary>
    public static void FireFan(Vector2 origin, Vector2 direction, int count, float spreadDeg, float speed,
        float spawnOffset = 0f, int damage = 1, float spawnTimeOffset = 0f)
    {
        if (count <= 0) return;
        float magSq = direction.sqrMagnitude;
        if (magSq < 0.000001f) direction = Vector2.down;
        else direction /= Mathf.Sqrt(magSq);

        float baseRad = Mathf.Atan2(direction.y, direction.x);
        float stepRad = spreadDeg * Mathf.Deg2Rad;
        float startRad = baseRad - stepRad * (count - 1) * 0.5f;
        float cosStep = Mathf.Cos(stepRad);
        float sinStep = Mathf.Sin(stepRad);
        float dx = Mathf.Cos(startRad);
        float dy = Mathf.Sin(startRad);

        EnemyBulletSystem.BeginBatch();
        for (int i = 0; i < count; i++)
        {
            EnemyBulletSystem.AddToBatch(
                origin.x + dx * spawnOffset,
                origin.y + dy * spawnOffset,
                dx * speed,
                dy * speed,
                damage,
                spawnTimeOffset);

            float nx = dx * cosStep - dy * sinStep;
            float ny = dx * sinStep + dy * cosStep;
            dx = nx;
            dy = ny;
        }
    }

    /// <summary>
    /// Fires a 360-degree radial ring of bullets evenly spaced around origin.
    /// </summary>
    public static void FireRing(Vector2 origin, int count, float speed, float angleOffsetDeg = 0f,
        float spawnOffset = 0f, int damage = 1, float spawnTimeOffset = 0f)
    {
        if (count <= 0) return;

        float startRad = angleOffsetDeg * Mathf.Deg2Rad;
        float stepRad = (2f * Mathf.PI) / count;
        float cosStep = Mathf.Cos(stepRad);
        float sinStep = Mathf.Sin(stepRad);
        float dx = Mathf.Cos(startRad);
        float dy = Mathf.Sin(startRad);

        EnemyBulletSystem.BeginBatch();
        for (int i = 0; i < count; i++)
        {
            EnemyBulletSystem.AddToBatch(
                origin.x + dx * spawnOffset,
                origin.y + dy * spawnOffset,
                dx * speed,
                dy * speed,
                damage,
                spawnTimeOffset);

            float nx = dx * cosStep - dy * sinStep;
            float ny = dx * sinStep + dy * cosStep;
            dx = nx;
            dy = ny;
        }
    }

    /// <summary>
    /// Fires a parallel wall of bullets moving along direction, spaced perpendicularly.
    /// </summary>
    public static void FireWall(Vector2 origin, Vector2 direction, int count, float spacing, float speed,
        float spawnOffset = 0f, int damage = 1, float spawnTimeOffset = 0f)
    {
        if (count <= 0) return;
        float magSq = direction.sqrMagnitude;
        if (magSq < 0.000001f) direction = Vector2.down;
        else direction /= Mathf.Sqrt(magSq);

        float vx = direction.x * speed;
        float vy = direction.y * speed;
        float perpX = -direction.y;
        float perpY = direction.x;
        float baseX = origin.x + direction.x * spawnOffset;
        float baseY = origin.y + direction.y * spawnOffset;
        float startOff = -spacing * (count - 1) * 0.5f;

        EnemyBulletSystem.BeginBatch();
        for (int i = 0; i < count; i++)
        {
            float o = startOff + i * spacing;
            EnemyBulletSystem.AddToBatch(baseX + perpX * o, baseY + perpY * o, vx, vy, damage, spawnTimeOffset);
        }
    }
}
