using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;


public enum ShootingType
{
    Round,
    Wall,
    Ring
}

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

    private void Update()
    {
        Value = value;
        if (FireRate == 0)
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
            if (visibleCheck.isVisible == false && ignoreVisibility == false) //check if player see this enemy
            {
                fireCooldown = secondsBeforeAttackAnimationTrigger / FireRate;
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
        if (player == null)
        {
            return;
        }
        Vector2 playerPosition = player.position;

        if (playerPosition == Vector2.zero)
        {
            return;
        }

        Vector2 enemyPosition = transform.position;
        Vector2 toPlayerDirection = playerPosition - enemyPosition;
        if (ignorePlayerTargeting)
        {
            toPlayerDirection = Vector2.down;
        }

        Vector2 toPlayerDirectionN = toPlayerDirection.normalized;


        switch (type)
        {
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
            case ShootingType.Wall:
            {
                float offsetAngle = 0;
                float angle = Mathf.Atan2(toPlayerDirectionN.y, toPlayerDirectionN.x);
                angle += (shootsOffcetAngle) * Mathf.Deg2Rad;

                if (shoots > 1)
                {
                    angle -= (shootsSeparateAngle) * Mathf.Deg2Rad;

                    if (shoots > 4)
                    {
                        angle -= (shootsSeparateAngle) * Mathf.Deg2Rad;
                    }
                }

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
                    angle += (shootsSeparateAngle) * Mathf.Deg2Rad;
                    toPlayerDirectionN = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)).normalized;
                }
            }
                break;
            case ShootingType.Ring:

                float nextAngle2 = 0;


                for (int i = 0; i < shoots; i++)
                {
                    float angle = Mathf.Atan2(toPlayerDirectionN.y, toPlayerDirectionN.x);
                    if (i > 0)
                    {
                        angle += (shootsSeparateAngle) * Mathf.Deg2Rad;
                    }

                    if (i == 0)
                    {
                        angle += shootsOffcetAngle * Mathf.Deg2Rad;
                    }

                    toPlayerDirectionN = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)).normalized;

                    //create ring form from projectine in same direction
                    Vector3 centerOfRing = toPlayerDirectionN * ringRadius;
                    Vector2 offset = transform.position - centerOfRing;
                    float startAngle = Mathf.Atan2(offset.y, offset.x);
                    float angleStep = (2 * Mathf.PI) / ballsInOneShoot;

                    for (int j = 0; j < ballsInOneShoot; j++)
                    {
                        float thisAngle = (angleStep * (j + 1)) + startAngle;

                        float x = centerOfRing.x + Mathf.Cos(thisAngle) * ringRadius;
                        float y = centerOfRing.y + Mathf.Sin(thisAngle) * ringRadius;

                        ShootWithAngle(transform.position - (new Vector3(x, y)), toPlayerDirectionN, 0);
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