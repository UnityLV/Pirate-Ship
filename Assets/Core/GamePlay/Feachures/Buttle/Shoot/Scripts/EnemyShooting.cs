using System;
using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemyShooting : MonoBehaviour
{
    public Rigidbody2D bulletPrefab;
    public float spawnOffset = 0.2f;
    public float FireRate;
    public float BulletSpeed;
    public float minimalDistanceToEnemy = 4f;
    private float fireCooldown;
    private Enemy enemy;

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
    

        Vector2 nearestEnemyPosition = player.position;

        if (nearestEnemyPosition == Vector2.zero || IsInsideAttackRange(nearestEnemyPosition) == false)
        {
            return;
        }

        Vector2 playerPosition = transform.position;
        Vector2 toEnemyDirection = nearestEnemyPosition - playerPosition;
        Rigidbody2D bullet = Instantiate(bulletPrefab,
            (Vector2)(transform.position + (Vector3)(toEnemyDirection.normalized * spawnOffset)),
            Quaternion.identity);
        Destroy(bullet.gameObject, 10f);
        bullet.linearVelocity = toEnemyDirection.normalized * BulletSpeed;
    }

    private bool IsInsideAttackRange(Vector2 nearestEnemyPosition)
    {
        return (nearestEnemyPosition - (Vector2)transform.position).sqrMagnitude <
               minimalDistanceToEnemy * minimalDistanceToEnemy;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Handles.DrawWireDisc(transform.position, Vector3.forward, minimalDistanceToEnemy);
    }
}