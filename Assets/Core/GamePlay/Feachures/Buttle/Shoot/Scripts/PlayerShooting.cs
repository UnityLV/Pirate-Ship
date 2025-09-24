using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public Rigidbody2D bulletPrefab;
    public float spawnOffset = 0.2f;
    public float FireRate;
    public float BulletSpeed;
    private float fireCooldown;

    private void Update()
    {
        if (player == null || bulletPrefab == null)
        {
            return;
        }

        fireCooldown -= Time.deltaTime * FireRate;
        if (fireCooldown <= 0)
        {
            Shoot();
            fireCooldown = 1;
        }
    }

    private void Shoot()
    {
        Vector2 nearestEnemyPosition = GetNearestVisibleEnemyPosition(out Enemy nearest);

        if (nearestEnemyPosition == Vector2.zero)
        {
            return;
        }
        Vector2 playerPosition = player.position;
        Vector2 toEnemyDirection = nearestEnemyPosition - playerPosition;
        Rigidbody2D bullet = Instantiate(bulletPrefab, (Vector2)(player.position + (Vector3)(toEnemyDirection.normalized * spawnOffset)),
            Quaternion.identity);
        Destroy(bullet.gameObject, 2f);
        bullet.linearVelocity = toEnemyDirection.normalized * BulletSpeed;
    }
    

    private Vector2 GetNearestVisibleEnemyPosition(out Enemy enemyNearest)
    {
        Vector3 playerPosition = player.position;
        float nearestDistance = float.MaxValue;
        Vector2 nearestEnemyPosition = Vector2.zero;
        enemyNearest = null;
        foreach (var enemy in enemyCollection.Where(e => e.isVisible))
        {
            float distance = (playerPosition - enemy.transform.position).sqrMagnitude;
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemyPosition = enemy.transform.position;
                enemyNearest = enemy;
            }
        }

        return nearestEnemyPosition;
    }
    
}