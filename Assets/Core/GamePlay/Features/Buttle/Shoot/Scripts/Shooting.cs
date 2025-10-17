using System;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;


public class Shooting : MonoBehaviour
{
    public Poolable bulletPrefab;
    public float FireRate;
    public float BulletSpeed;
    public int extraBulletsCount;
    public float bulletsSeparateAngle = 20;
    public float bulletsOffcetAngle = 0;
    public float spawnOffset = 0.2f;
    private float fireCooldown = 1;
    private VisibleCheck visibleCheck;
    public bool ignoreVisibility;
    public bool startWithDelay = true;
    public float rotationSpeed = 0;
    public bool wall;
    public float secondsBeforeAttackAnimationTrigger;
    public UnityEvent animationTrigger;
    public UnityEvent onShoot;
    private bool animationTriggered;

    private void Awake()
    {
        visibleCheck = GetComponentInChildren<VisibleCheck>();
        fireCooldown = startWithDelay ? 1 : 0;
    }

    private void Update()
    {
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
            bulletsOffcetAngle += rotationSpeed * Time.deltaTime;
        }
    }

    private void Shoot()
    {
        Vector2 playerPosition = player.position;

        if (playerPosition == Vector2.zero)
        {
            return;
        }

        Vector2 enemyPosition = transform.position;
        Vector2 toPlayerDirection = playerPosition - enemyPosition;
        ShootWithAngle(transform.position, toPlayerDirection, bulletsOffcetAngle);
        if (wall)
        {
            float nextAngle = bulletsSeparateAngle;

            for (int i = 0; i < extraBulletsCount; i++)
            {
                Vector3 offcet = Vector3.Cross(Vector3.forward, toPlayerDirection.normalized);

                if (i % 2 == 0)
                {
                    ShootWithAngle(transform.position + (offcet * nextAngle), toPlayerDirection, bulletsOffcetAngle);
                }
                else
                {
                    ShootWithAngle(transform.position - (offcet * nextAngle), toPlayerDirection, bulletsOffcetAngle);
                    nextAngle += bulletsSeparateAngle;
                }
            }
        }
        else
        {
            float nextAngle = bulletsSeparateAngle;

            for (int i = 0; i < extraBulletsCount; i++)
            {
                if (i % 2 == 0)
                {
                    ShootWithAngle(transform.position, toPlayerDirection, bulletsOffcetAngle + nextAngle);
                }
                else
                {
                    ShootWithAngle(transform.position, toPlayerDirection, bulletsOffcetAngle - nextAngle);
                    nextAngle += bulletsSeparateAngle;
                }
            }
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