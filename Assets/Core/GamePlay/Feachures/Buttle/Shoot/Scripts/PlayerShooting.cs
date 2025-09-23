using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public Rigidbody2D bulletPrefab;
    public float spawnOffset = 0.2f;
    public float FireRate;
    public float BulletSpeed;
    public float minimalDistanceToEnemy = 4f;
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
        Vector2 nearestEnemyPosition = GetNearestEnemyPosition();

        if (nearestEnemyPosition == Vector2.zero || IsInsideAttackRange(nearestEnemyPosition) == false)
        {
            return;
        }
        Vector2 playerPosition = player.position;
        Vector2 toEnemyDirection = nearestEnemyPosition - playerPosition;
        Rigidbody2D bullet = Instantiate(bulletPrefab, (Vector2)(player.position + (Vector3)(toEnemyDirection.normalized * spawnOffset)),
            Quaternion.identity);
        Destroy(bullet.gameObject, 1f);
        bullet.linearVelocity = toEnemyDirection.normalized * BulletSpeed;
    }

    private bool IsInsideAttackRange(Vector2 nearestEnemyPosition)
    {
        return (nearestEnemyPosition - (Vector2)player.position).sqrMagnitude < minimalDistanceToEnemy * minimalDistanceToEnemy;
    }

    private Vector2 GetNearestEnemyPosition()
    {
        Vector3 playerPosition = player.position;
        float nearestDistance = float.MaxValue;
        Vector2 nearestEnemyPosition = Vector2.zero;
        foreach (var enemy in enemyCollection)
        {
            float distance = (playerPosition - enemy.transform.position).sqrMagnitude;
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemyPosition = enemy.transform.position;
            }
        }

        return nearestEnemyPosition;
    }

    private void OnDrawGizmos()
    {
        if (player == null)
        {
            return;
        }
        Gizmos.color = Color.red;
        Handles.DrawWireDisc(player.position, Vector3.forward, minimalDistanceToEnemy);
    }
}