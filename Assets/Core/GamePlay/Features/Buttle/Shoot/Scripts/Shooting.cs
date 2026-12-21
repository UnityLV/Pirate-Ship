using System;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;


public enum ShootingType
{
    Round,
    Wall,
    Ring
}

/// <summary>
/// enemy bullet emitter supporting Round (fan), Wall (parallel lines) and Ring patterns
/// </summary>
public class Shooting : MonoBehaviour
{
    public Poolable bulletPrefab;
    public float FireRate;
    public float BulletSpeed;
    public int shoots;
    public int ballsInOneShoot;
    public float ringRadius;
    public float bulletsSeparate = 20;
    public float shootsOffcetAngle = 0;
    public float shootsSeparateAngle = 0;
    public float spawnOffset = 0.2f;

    public float rotationSpeed = 0;
    public ShootingType type;
    public float secondsBeforeAttackAnimationTrigger;
    public int uniqueId;
    private bool animationTriggered;
    public bool ignoreVisibility;
    // waits one cycle on enable so newly spawned enemies don't instant-fire
    public bool startWithDelay = true;
    public bool ignorePlayerTargeting;
    [Range(0, 5)] public float value;
    public UnityEvent animationTrigger;
    public UnityEvent onShoot;
    public static float Value;
    private VisibleCheck visibleCheck;
    private float fireCooldown = 1;
    private bool useInstancedBullets;
    private float instancedHitRadius = 0.33f;
    private int instancedDamage = 1;

    private void Awake()
    {
        visibleCheck = GetComponentInChildren<VisibleCheck>();
        fireCooldown = startWithDelay ? 1 : 0;
        CacheBulletMode();
    }

    private void CacheBulletMode()
    {
        useInstancedBullets = false;
        if (bulletPrefab == null) return;
        // Any standard EnemyBall prefab without Animator/Health runs through the zero-Rigidbody instanced system
        if (bulletPrefab.TryGetComponent(out EnemyBall _) &&
            !bulletPrefab.TryGetComponent(out Health _) &&
            bulletPrefab.GetComponent<Animator>() == null)
        {
            useInstancedBullets = true;
            float s = Mathf.Max(Mathf.Abs(bulletPrefab.transform.localScale.x), Mathf.Abs(bulletPrefab.transform.localScale.y));
            if (bulletPrefab.TryGetComponent(out CircleCollider2D col))
            {
                instancedHitRadius = Mathf.Max(0.1f, col.radius * s);
            }
            if (bulletPrefab.TryGetComponent(out GiveDamageOnTrigger dmg))
            {
                instancedDamage = dmg.damageAmount;
            }
            EnemyBullets.ConfigureShared(instancedHitRadius, instancedDamage);
            if (bulletPrefab.TryGetComponent(out SpriteRenderer sr) && sr.sprite != null)
            {
                EnemyBulletSystem.ConfigureFromPrefab(sr.sprite, sr.color, s);
            }
        }
    }

    private void OnEnable()
    {
        fireCooldown = startWithDelay ? 1 : 0;
        animationTriggered = false;
    }

    private void Update()
    {
        Value = value;
        if (FireRate <= 0)
        {
            return;
        }

        if (player == null || bulletPrefab == null)
        {
            return;
        }

        if (player.gameObject.activeSelf == false)
        {
            return;
        }

        float dt = Time.deltaTime;
        if (rotationSpeed != 0)
        {
            shootsOffcetAngle += rotationSpeed * dt;
        }

        fireCooldown -= dt * FireRate;

        if (fireCooldown / FireRate < secondsBeforeAttackAnimationTrigger && animationTriggered == false)
        {
            animationTrigger.Invoke();
            animationTriggered = true;
        }

        if (fireCooldown <= 0)
        {
            if (ignoreVisibility == false && (visibleCheck == null || visibleCheck.isVisible == false))
            {
                fireCooldown = Mathf.Max(0.1f, secondsBeforeAttackAnimationTrigger * FireRate);
                return;
            }

            float ageOffsetSec = (useInstancedBullets && rotationSpeed != 0f) ? (fireCooldown / FireRate) : 0f;
            float angleOverride = shootsOffcetAngle + rotationSpeed * ageOffsetSec;
            ShootInternal(angleOverride, ageOffsetSec);
            fireCooldown = Random.Range(0.9f, 1.1f);
            animationTriggered = false;
        }
    }

    [Button]
    public void Shoot()
    {
        ShootInternal(shootsOffcetAngle, 0f);
    }

    private void ShootInternal(float effectiveOffsetAngle, float spawnTimeOffset)
    {
        if (player == null || bulletPrefab == null)
        {
            return;
        }
        Vector2 playerPosition = player.position;
        Vector2 enemyPosition = transform.position;
        Vector2 toPlayerDirection = playerPosition - enemyPosition;
        if (ignorePlayerTargeting || toPlayerDirection.sqrMagnitude < 0.0001f)
        {
            toPlayerDirection = Vector2.down;
        }

        Vector2 toPlayerDirectionN = toPlayerDirection.normalized;


        if (useInstancedBullets)
        {
            EnemyBulletSystem.BeginBatch();
        }

        switch (type)
        {
            // symmetric fan around aim direction: center, then +step, -step, ...
            case ShootingType.Round:
            {
                float baseRad = Mathf.Atan2(toPlayerDirectionN.y, toPlayerDirectionN.x) + effectiveOffsetAngle * Mathf.Deg2Rad;
                ShootNormalized(enemyPosition, new Vector2(Mathf.Cos(baseRad), Mathf.Sin(baseRad)), spawnTimeOffset);
                float stepRad = shootsSeparateAngle * Mathf.Deg2Rad;
                float nextRad = stepRad;

                for (int i = 0; i < shoots; i++)
                {
                    if (i % 2 == 0)
                    {
                        float a = baseRad + nextRad;
                        ShootNormalized(enemyPosition, new Vector2(Mathf.Cos(a), Mathf.Sin(a)), spawnTimeOffset);
                    }
                    else
                    {
                        float a = baseRad - nextRad;
                        ShootNormalized(enemyPosition, new Vector2(Mathf.Cos(a), Mathf.Sin(a)), spawnTimeOffset);
                        nextRad += stepRad;
                    }
                }
            }
                break;
            // parallel rows laid perpendicular to each shot direction
            case ShootingType.Wall:
            {
                float stepRad = shootsSeparateAngle * Mathf.Deg2Rad;
                float angle = Mathf.Atan2(toPlayerDirectionN.y, toPlayerDirectionN.x)
                              + (effectiveOffsetAngle - shootsSeparateAngle * (shoots - 1) * 0.5f) * Mathf.Deg2Rad;
                float cosStep = Mathf.Cos(stepRad);
                float sinStep = Mathf.Sin(stepRad);
                Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

                for (int j = 0; j < shoots; j++)
                {
                    ShootNormalized(enemyPosition, dir, spawnTimeOffset);
                    float wallBallDistance = bulletsSeparate;
                    Vector2 perp = new Vector2(-dir.y, dir.x);
                    for (int i = 0; i < ballsInOneShoot - 1; i++)
                    {
                        if (i % 2 == 0)
                        {
                            ShootNormalized(enemyPosition + perp * wallBallDistance, dir, spawnTimeOffset);
                        }
                        else
                        {
                            ShootNormalized(enemyPosition - perp * wallBallDistance, dir, spawnTimeOffset);
                            wallBallDistance += bulletsSeparate;
                        }
                    }

                    dir = new Vector2(dir.x * cosStep - dir.y * sinStep, dir.x * sinStep + dir.y * cosStep);
                }
            }
                break;
            // circular cluster offset forward by ringRadius, flying together in shotDir
            case ShootingType.Ring:
            {
                if (ballsInOneShoot <= 0)
                {
                    break;
                }

                float baseAngle = Mathf.Atan2(toPlayerDirectionN.y, toPlayerDirectionN.x) + effectiveOffsetAngle * Mathf.Deg2Rad;
                float shootStepRad = shootsSeparateAngle * Mathf.Deg2Rad;
                float angleStep = (2f * Mathf.PI) / ballsInOneShoot;
                float cosRingStep = Mathf.Cos(angleStep);
                float sinRingStep = Mathf.Sin(angleStep);

                for (int i = 0; i < shoots; i++)
                {
                    float angle = baseAngle + i * shootStepRad;
                    Vector2 shotDir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    Vector2 centerOfRing = enemyPosition + shotDir * ringRadius;
                    // Start opposite shotDir (matches original atan2(-shotDir.y, -shotDir.x))
                    Vector2 radial = new Vector2(-shotDir.x * ringRadius, -shotDir.y * ringRadius);

                    for (int j = 0; j < ballsInOneShoot; j++)
                    {
                        ShootNormalized(centerOfRing + radial, shotDir, spawnTimeOffset);
                        radial = new Vector2(
                            radial.x * cosRingStep - radial.y * sinRingStep,
                            radial.x * sinRingStep + radial.y * cosRingStep);
                    }
                }
            }
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }


        onShoot.Invoke();
    }

    private void ShootNormalized(Vector2 from, Vector2 dirN, float spawnTimeOffset)
    {
        Vector2 spawnPos = new Vector2(from.x + dirN.x * spawnOffset, from.y + dirN.y * spawnOffset);

        if (useInstancedBullets)
        {
            EnemyBulletSystem.AddToBatch(spawnPos.x, spawnPos.y, dirN.x * BulletSpeed, dirN.y * BulletSpeed, instancedDamage, spawnTimeOffset);
            return;
        }

        Poolable bullet = bulletPrefab.InstantiateFromPool(spawnPos);
        bullet.GetComponentCached<EnemyBall>().rb.linearVelocity = dirN * BulletSpeed;
    }
}