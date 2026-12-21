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

    private void Awake()
    {
        visibleCheck = GetComponentInChildren<VisibleCheck>();
        fireCooldown = startWithDelay ? 1 : 0;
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

        fireCooldown -= Time.deltaTime * FireRate;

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

            Shoot();
            fireCooldown = Random.Range(0.9f, 1.1f);
            animationTriggered = false;
        }

        if (rotationSpeed != 0)
        {
            shootsOffcetAngle += rotationSpeed * Time.deltaTime;
        }
    }

    [Button]
    public void Shoot()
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


        switch (type)
        {
            // symmetric fan around aim direction: center, then +step, -step, ...
            case ShootingType.Round:
            {
                ShootWithAngle(transform.position, toPlayerDirection, shootsOffcetAngle);
                float nextAngle = shootsSeparateAngle;

                for (int i = 0; i < shoots; i++)
                {
                    if (i % 2 == 0)
                    {
                        ShootWithAngle(transform.position, toPlayerDirection, shootsOffcetAngle + nextAngle);
                    }
                    else
                    {
                        ShootWithAngle(transform.position, toPlayerDirection, shootsOffcetAngle - nextAngle);
                        nextAngle += shootsSeparateAngle;
                    }
                }
            }
                break;
            // parallel rows laid perpendicular to each shot direction
            case ShootingType.Wall:
            {
                float angle = Mathf.Atan2(toPlayerDirectionN.y, toPlayerDirectionN.x);
                angle += (shootsOffcetAngle - shootsSeparateAngle * (shoots - 1) * 0.5f) * Mathf.Deg2Rad;

                toPlayerDirectionN = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)).normalized;

                for (int j = 0; j < shoots; j++)
                {
                    ShootWithAngle(transform.position, toPlayerDirectionN, 0);
                    float wallBallDistance = bulletsSeparate;
                    Vector3 offcet = Vector3.Cross(Vector3.forward, toPlayerDirectionN);
                    for (int i = 0; i < ballsInOneShoot - 1; i++)
                    {
                        if (i % 2 == 0)
                        {
                            ShootWithAngle(transform.position + (offcet * wallBallDistance), toPlayerDirectionN, 0);
                        }
                        else
                        {
                            ShootWithAngle(transform.position - (offcet * wallBallDistance), toPlayerDirectionN, 0);
                            wallBallDistance += bulletsSeparate;
                        }
                    }

                    angle = Mathf.Atan2(toPlayerDirectionN.y, toPlayerDirectionN.x);
                    angle += shootsSeparateAngle * Mathf.Deg2Rad;
                    toPlayerDirectionN = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)).normalized;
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

                float baseAngle = Mathf.Atan2(toPlayerDirectionN.y, toPlayerDirectionN.x) + shootsOffcetAngle * Mathf.Deg2Rad;
                float angleStep = (2f * Mathf.PI) / ballsInOneShoot;

                for (int i = 0; i < shoots; i++)
                {
                    float angle = baseAngle + i * shootsSeparateAngle * Mathf.Deg2Rad;
                    Vector2 shotDir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

                    Vector3 centerOfRing = transform.position + (Vector3)(shotDir * ringRadius);
                    float startAngle = Mathf.Atan2(-shotDir.y, -shotDir.x);

                    for (int j = 0; j < ballsInOneShoot; j++)
                    {
                        float thisAngle = angleStep * j + startAngle;
                        Vector3 spawnPos = centerOfRing + new Vector3(Mathf.Cos(thisAngle), Mathf.Sin(thisAngle)) * ringRadius;
                        ShootWithAngle(spawnPos, shotDir, 0);
                    }
                }
            }
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }


        onShoot.Invoke();
    }

    private void ShootWithAngle(Vector3 from, Vector3 direction, float angle)
    {
        // Преобразуем направление в угол в градусах
        float mainAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        float newAngle = mainAngle + angle;

        Vector2 newDirection = new Vector2(Mathf.Cos(newAngle * Mathf.Deg2Rad), Mathf.Sin(newAngle * Mathf.Deg2Rad));

        Shoot(from, newDirection);
    }

    private void Shoot(Vector3 from, Vector2 direction)
    {
        Poolable bullet =
            bulletPrefab.InstantiateFromPool((Vector2)(from + (Vector3)(direction.normalized * spawnOffset)));

        bullet.GetComponentCached<EnemyBall>().rb.linearVelocity = direction.normalized * BulletSpeed;
    }
}