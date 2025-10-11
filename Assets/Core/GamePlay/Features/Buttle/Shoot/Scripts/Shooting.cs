using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;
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
    public float rotationSpeed = 0;

    public float secondsBeforeAttackAnimationTrigger;
    public UnityEvent animationTrigger;
    public UnityEvent onShoot;
    private bool animationTriggered;

    private void Awake()
    {
        visibleCheck = GetComponentInChildren<VisibleCheck>();
        fireCooldown = 1;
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

        ShootWithAngle(toPlayerDirection, bulletsOffcetAngle);
        float nextAngle = bulletsSeparateAngle;

        for (int i = 0; i < extraBulletsCount; i++)
        {
            if (i % 2 == 0)
            {
                ShootWithAngle(toPlayerDirection, bulletsOffcetAngle + nextAngle);
            }
            else
            {
                ShootWithAngle(toPlayerDirection, bulletsOffcetAngle - nextAngle);
                nextAngle += bulletsSeparateAngle;
            }
        }
        onShoot.Invoke();
    }

    private void ShootWithAngle(Vector3 direction, float angle)
    {
        // Преобразуем направление в угол в градусах
        float mainAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        float newAngle = mainAngle + angle;

        Vector2 newDirection = new Vector2(Mathf.Cos(newAngle * Mathf.Deg2Rad), Mathf.Sin(newAngle * Mathf.Deg2Rad));

        Shoot(newDirection);
    }

    private void Shoot(Vector2 direction)
    {
        Poolable bullet = bulletPrefab.GetFromPool((Vector2)(transform.position + (Vector3)(direction.normalized * spawnOffset)));
        
        //bullet.GetComponentCached<BallMovement>().velocity = direction.normalized * BulletSpeed;
    }
}