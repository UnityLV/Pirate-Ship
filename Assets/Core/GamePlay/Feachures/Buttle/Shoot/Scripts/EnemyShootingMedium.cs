using System;
using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemyShootingMedium : MonoBehaviour
{
    public Rigidbody2D bulletPrefab;
    public float spawnOffset = 0.2f;
    public float FireRate;
    public float BulletSpeed;
    private float fireCooldown;
    private Enemy enemy;
    public float minimalDistanceToEnemy = 4f;

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
    }

    private void Update()
    {
        if (player == null || bulletPrefab == null)
        {
            return;
        }

        fireCooldown -= Time.deltaTime * FireRate;
        if (fireCooldown <= 0)
        {
            if (enemy.isVisible == false)
            {
                return;
            }
            Shoot();
            fireCooldown = 1;
        }
    }

    private void Shoot()
    {
     

        Vector2 playerPosition = player.position;

        if (playerPosition == Vector2.zero || IsInsideAttackRange(playerPosition) == false)
        {
            return;
        }

        Vector2 enemyPosition = transform.position;
        Vector2 toPlayerDirection = playerPosition - enemyPosition;

        Shoot(toPlayerDirection);
        ShootFan(toPlayerDirection, 20f);
    }

    private bool IsInsideAttackRange(Vector2 nearestEnemyPosition)
    {
        return (nearestEnemyPosition - (Vector2)transform.position).sqrMagnitude <
               minimalDistanceToEnemy * minimalDistanceToEnemy;
    }

    private void ShootFan(Vector2 mainDirection, float angle)
    {
        // Преобразуем направление в угол в градусах
        float mainAngle = Mathf.Atan2(mainDirection.y, mainDirection.x) * Mathf.Rad2Deg;

        // Вычисляем углы для двух дополнительных снарядов
        float angle1 = mainAngle + angle;
        float angle2 = mainAngle - angle;

        // Преобразуем углы обратно в направления (векторы)
        Vector2 direction1 = new Vector2(Mathf.Cos(angle1 * Mathf.Deg2Rad), Mathf.Sin(angle1 * Mathf.Deg2Rad));
        Vector2 direction2 = new Vector2(Mathf.Cos(angle2 * Mathf.Deg2Rad), Mathf.Sin(angle2 * Mathf.Deg2Rad));

        // Выстреливаем дополнительными снарядами
        Shoot(direction1);
        Shoot(direction2);
    }

    private void Shoot(Vector2 direction)
    {
        Rigidbody2D bullet = Instantiate(bulletPrefab,
            (Vector2)(transform.position + (Vector3)(direction.normalized * spawnOffset)),
            Quaternion.identity);
        Destroy(bullet.gameObject, 10f);
        bullet.linearVelocity = direction.normalized * BulletSpeed;
    }

    private void OnDrawGizmos()
    {
        Handles.color = Color.red;
        Handles.DrawWireDisc(transform.position, Vector3.forward, minimalDistanceToEnemy);
    }
}