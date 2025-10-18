using System.Collections.Generic;
using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;

public class PlayerShootingSystem : MonoBehaviour
{
    public float FireRate = 1;
    public float ExtraFireRate = 0;

    private float fireCooldown;
    private List<PlayerBallsSpawner> activeSpawners = new();

    public readonly Vector2 defaultFirePositon = new Vector2(0, 0.7f);

    public void StartMe(PlayerBallsSpawner spawner) => activeSpawners.Add(spawner);
    public void Forget(PlayerBallsSpawner spawner) => activeSpawners.Remove(spawner);

    private void Update()
    {
        if (player == null) return;

        fireCooldown -= Time.deltaTime * (FireRate + ExtraFireRate);
        if (fireCooldown <= 0)
        {
            Vector2 shootDisplacement = GetShootDirection();

            if (shootDisplacement == Vector2.zero)
            {
                fireCooldown = 2;
                return;
            }

            Vector2 predictedTargetPosition = (Vector2)player.position + shootDisplacement;


            {
                                 
                var gunModule = player.GetComponentsInChildren<ModuleGunView>().Random();
                if (gunModule != null)
                {
                    transform.position = gunModule.transform.position + new Vector3(0,0.9f);
                }
                else
                {
                    transform.localPosition = playerShootingSystem.defaultFirePositon;
                }
                
                var spawner = activeSpawners[0];
                Vector2 spawnPos = transform.position;
                float toTargetDistance = (predictedTargetPosition - spawnPos).magnitude;
                float arcHeight = Mathf.Max(toTargetDistance, 1f) *
                                  spawner.arcHeightFactor; // или адаптивную высоту, если используешь

                Vector2 controlPoint = (spawnPos + predictedTargetPosition) * 0.5f + Vector2.up * arcHeight;

                // Касательная к дуге в т.0 — ЭТО ВЕКТОР НАЧАЛЬНОЙ VELOCITY!
                Vector2 initialVelocity = (controlPoint - spawnPos);
                SetDirection(transform, initialVelocity);
                
    
            }


            foreach (var spawner in activeSpawners)
            {
                spawner.Spawn(predictedTargetPosition, shootDisplacement.magnitude);
            }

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
        Vector2 velocity = Vector2.zero;

        foreach (Transform target in GetTargets())
        {
            float distance = (playerPosition - target.transform.position).sqrMagnitude;
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemyPosition = target.transform.position;
                nearest = target;

                if (nearest.TryGetComponent(out EnemySharkMovement shark))
                    velocity = shark.moveVector;
                if (nearest.TryGetComponent(out EnemyMovement enemyMovement))
                    velocity = enemyMovement.rb.linearVelocity;
            }
        }

        if (nearest == null) return Vector2.zero;

        if (velocity != Vector2.zero)
        {
            nearestEnemyPosition = PredictEnemyPosition(nearestEnemyPosition, velocity * 0.95f, playerPosition,
                PlayerBallsSpawner.BulletSpeed);
        }

        return nearestEnemyPosition - (Vector2)playerPosition;
    }

    private static IEnumerable<Transform> GetTargets()
    {
        if (Boss.Current != null && Boss.Current.IsVisible && Boss.Current.GetComponent<Health>().enabled)
        {
            yield return Boss.Current.transform;
            yield break;
        }
        foreach (var e in enemyCollection)
            if (e.isVisible)
                yield return e.transform;
        if (GoldChest.Current != null && GoldChest.Current.visible)
            yield return GoldChest.Current.transform;
    }

    private Vector2 PredictEnemyPosition(Vector2 enemyPos, Vector2 enemyVelocity, Vector2 shooterPos,
        float projectileSpeed)
    {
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