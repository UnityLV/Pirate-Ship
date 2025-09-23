using System;
using UnityEngine;
using static Linker;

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
        Vector2 nearestEnemyPosition = Vector2.zero;
        Vector2 playerPosition = player.position;
        Vector2 toEnemyDirection = nearestEnemyPosition - playerPosition;
        Rigidbody2D bullet = Instantiate(bulletPrefab, player.position + (Vector3)(toEnemyDirection.normalized *spawnOffset),
            Quaternion.identity);
        Destroy(bullet.gameObject, 1f);
        bullet.linearVelocity = toEnemyDirection.normalized * BulletSpeed;
    }
}