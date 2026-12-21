using System.Collections.Generic;
using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;

/// <summary>
/// auto-fires registered spawners at the nearest visible target with lead prediction
/// </summary>
public class PlayerShootingSystem : MonoBehaviour
{
    public float FireRate = 1;
    public float ExtraFireRate = 0;

    private float fireCooldown;
    private readonly List<PlayerBallsSpawner> activeSpawners = new();
    private readonly List<ModuleGunView> gunModuleBuffer = new();
    private Boss cachedBoss;
    private Health cachedBossHealth;

    public readonly Vector2 defaultFirePositon = new Vector2(0, 0.7f);

    public void StartMe(PlayerBallsSpawner spawner) => activeSpawners.Add(spawner);
    public void Forget(PlayerBallsSpawner spawner) => activeSpawners.Remove(spawner);

    private void Update()
    {
        if (player == null || activeSpawners.Count == 0) return;

        fireCooldown -= Time.deltaTime * (FireRate + ExtraFireRate);
        if (fireCooldown <= 0)
        {
            Vector2 shootDisplacement = GetShootDirection();

            if (shootDisplacement == Vector2.zero)
            {
                // Poll briefly instead of sleeping 2s so cannons fire the moment a target enters view
                fireCooldown = 0.05f;
                return;
            }

            Vector2 predictedTargetPosition = (Vector2)player.position + shootDisplacement;

            player.GetComponentsInChildren(false, gunModuleBuffer);
            ModuleGunView gunModule = gunModuleBuffer.Count > 0
                ? gunModuleBuffer[Random.Range(0, gunModuleBuffer.Count)]
                : null;
            if (gunModule != null)
            {
                transform.position = gunModule.transform.position + new Vector3(0, 0.9f);
            }
            else
            {
                transform.localPosition = playerShootingSystem.defaultFirePositon;
            }

            var spawner = activeSpawners[0];
            Vector2 spawnPos = transform.position;
            float toTargetDistance = (predictedTargetPosition - spawnPos).magnitude;
            float arcHeightFactor = spawner.PreviewArcHeightFactor(predictedTargetPosition);
            float arcHeight = Mathf.Max(toTargetDistance, 1f) * arcHeightFactor;

            Vector2 controlPoint = (spawnPos + predictedTargetPosition) * 0.5f + Vector2.up * arcHeight;
            Vector2 initialVelocity = controlPoint - spawnPos;
            SetDirection(transform, initialVelocity);

            foreach (var s in activeSpawners)
            {
                s.Spawn(predictedTargetPosition, shootDisplacement.magnitude);
            }
            FranticWaterVfx.SpawnCannonSmoke(spawnPos, 4);

            fireCooldown = 1;
        }
    }

    private void SetDirection(Transform obj, Vector2 dir)
    {
        if (obj == null || dir == Vector2.zero) return;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        obj.rotation = Quaternion.Euler(0, 0, angle);
    }

    private Vector2 GetShootDirection()
    {
        Vector3 playerPosition = player.position;
        float nearestDistance = float.MaxValue;
        Vector2 nearestEnemyPosition = (Vector2)playerPosition;
        Transform nearest = null;

        // Zero-GC target selection: visible Boss first, otherwise nearest visible alive Enemy or GoldChest
        if (Boss.Current != null && Boss.Current.IsVisible)
        {
            if (cachedBoss != Boss.Current)
            {
                cachedBoss = Boss.Current;
                cachedBossHealth = cachedBoss.GetComponent<Health>();
            }
            if (cachedBossHealth != null && cachedBossHealth.enabled)
            {
                nearest = cachedBoss.transform;
                nearestEnemyPosition = nearest.position;
                nearestDistance = 0f;
            }
        }
        else if (cachedBoss != null)
        {
            cachedBoss = null;
            cachedBossHealth = null;
        }

        if (nearest == null)
        {
            foreach (var e in enemyCollection)
            {
                if (e == null || !e.isVisible || !e.IsAlive) continue;
                Vector3 ep = e.transform.position;
                float dx = playerPosition.x - ep.x;
                float dy = playerPosition.y - ep.y;
                float distSq = dx * dx + dy * dy;
                if (distSq < nearestDistance)
                {
                    nearestDistance = distSq;
                    nearestEnemyPosition = ep;
                    nearest = e.transform;
                }
            }

            if (GoldChest.Current != null && GoldChest.Current.visible)
            {
                Vector3 cp = GoldChest.Current.transform.position;
                float dx = playerPosition.x - cp.x;
                float dy = playerPosition.y - cp.y;
                float distSq = dx * dx + dy * dy;
                if (distSq < nearestDistance)
                {
                    nearestEnemyPosition = cp;
                    nearest = GoldChest.Current.transform;
                }
            }
        }

        if (nearest == null) return Vector2.zero;

        Vector2 velocity = Vector2.zero;
        if (nearest.TryGetComponent(out EnemySharkMovement shark))
            velocity = shark.moveVector;
        else if (nearest.TryGetComponent(out EnemyMovement enemyMovement) && enemyMovement.rb != null)
            velocity = enemyMovement.rb.linearVelocity;

        if (velocity != Vector2.zero && PlayerBallsSpawner.BulletSpeed > 0f)
        {
            nearestEnemyPosition = PredictEnemyPosition(nearestEnemyPosition, velocity, playerPosition,
                PlayerBallsSpawner.BulletSpeed);
        }

        return nearestEnemyPosition - (Vector2)playerPosition;
    }

    // solves quadratic intercept; falls back to distance/speed when no valid root exists
    private Vector2 PredictEnemyPosition(Vector2 enemyPos, Vector2 enemyVelocity, Vector2 shooterPos,
        float projectileSpeed)
    {
        if (projectileSpeed <= 0f) return enemyPos;
        Vector2 displacement = enemyPos - (Vector2)shooterPos;
        float a = Vector2.Dot(enemyVelocity, enemyVelocity) - projectileSpeed * projectileSpeed;
        float b = 2f * Vector2.Dot(enemyVelocity, displacement);
        float c = Vector2.Dot(displacement, displacement);

        float discriminant = b * b - 4f * a * c;
        if (discriminant < 0f || Mathf.Abs(a) < 0.001f)
        {
            float time = displacement.magnitude / projectileSpeed;
            return enemyPos + enemyVelocity * time;
        }

        float sqrtDiscriminant = Mathf.Sqrt(discriminant);
        float t1 = (-b + sqrtDiscriminant) / (2f * a);
        float t2 = (-b - sqrtDiscriminant) / (2f * a);

        float timeToHit = Mathf.Min(t1, t2);
        if (timeToHit < 0f) timeToHit = Mathf.Max(t1, t2);

        if (timeToHit < 0f) return enemyPos;

        return enemyPos + enemyVelocity * timeToHit;
    }
}