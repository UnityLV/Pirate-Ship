using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerShootingSystem : MonoBehaviour
{
    public float FireRate;

    private float fireCooldown;
    private List<PlayerBallsSpawner> activeSpawners = new();
    public float ExtraFireRate = 0; //from upgrades

    public void StartMe(PlayerBallsSpawner spawner)
    {
        activeSpawners.Add(spawner);
    }

    public void Forget(PlayerBallsSpawner spawner)
    {
        activeSpawners.Remove(spawner);
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        fireCooldown -= Time.deltaTime * (FireRate + ExtraFireRate);
        if (fireCooldown <= 0)
        {
            Vector2 direction = GetShootDirection();

            if (direction == Vector2.zero)
            {
                fireCooldown = 2;
                return;
            }

            shootingRotator.SetDirection(direction); //set direction to root of all spawners
            FindFirstObjectByType<ModuleGunView>()?.LookAt(direction);
            foreach (var spawner in activeSpawners)
            {
                spawner.Spawn();
            }

            fireCooldown = 1;
        }
    }

    private Vector2 GetShootDirection()
    {
        if (Boss.Current != null)
        {
            if (Boss.Current.IsVisible && Boss.Current.TryGetComponent(out Health health) && health.enabled)
            {
                return Boss.Current.transform.position - player.transform.position;
            }
        }

        return GetNearestVisibleEnemyDirection();
    }

    private Vector2 GetNearestVisibleEnemyDirection()
    {
        Vector3 playerPosition = player.position;
        float nearestDistance = float.MaxValue;
        Vector2 nearestEnemyPosition = (Vector2)playerPosition;
        Transform nearest = null;

        foreach (Transform target in GetTargets())
        {
            float distance = (playerPosition - target.transform.position).sqrMagnitude;
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemyPosition = target.transform.position;
                nearest = target;
            }
        }

        if (nearest == null)
        {
            return Vector2.zero;
        }

        Vector2 velocity = Vector2.zero;

        if (nearest.TryGetComponent(out EnemySharkMovement shark))
        {
            //add velocity overshoot
            velocity = shark.moveVector;
        }


        if (nearest.TryGetComponent(out EnemyMovement enemyMovement))
        {
            //add velocity overshoot
            velocity = enemyMovement.rb.linearVelocity;
        }

        if (velocity != Vector2.zero)
        {
            nearestEnemyPosition = PredictEnemyPosition(nearestEnemyPosition, velocity * 0.95f, playerPosition
                , PlayerBallsSpawner.BulletSpeed);
        }

        Vector2 result = nearestEnemyPosition - (Vector2)playerPosition;


        return result;
    }

    private static IEnumerable<Transform> GetTargets()
    {
        foreach (var e in enemyCollection)
            if (e.isVisible)
                yield return e.transform;

        if (GoldChest.Current != null && GoldChest.Current.visible)
            yield return GoldChest.Current.transform;
    }


    private Vector2 PredictEnemyPosition(Vector2 enemyPos, Vector2 enemyVelocity, Vector2 shooterPos,
        float projectileSpeed)
    {
        // float distance = (enemyPos - shooterPos).magnitude;
        //
        // float time = distance / projectileSpeed;
        //
        // return enemyPos + enemyVelocity * time;

        Vector2 displacement = enemyPos - shooterPos;
        float a = Vector2.Dot(enemyVelocity, enemyVelocity) - projectileSpeed * projectileSpeed;
        float b = 2f * Vector2.Dot(enemyVelocity, displacement);
        float c = Vector2.Dot(displacement, displacement);

        float discriminant = b * b - 4f * a * c;

        if (discriminant < 0f || Mathf.Abs(a) < 0.001f)
        {
            // Нет решения, либо скорость врага слишком мала - считаем по простому
            float time = displacement.magnitude / projectileSpeed;
            return enemyPos + enemyVelocity * time;
        }

        float sqrtDiscriminant = Mathf.Sqrt(discriminant);
        float t1 = (-b + sqrtDiscriminant) / (2f * a);
        float t2 = (-b - sqrtDiscriminant) / (2f * a);

        float timeToHit = Mathf.Min(t1, t2);
        if (timeToHit < 0f)
            timeToHit = Mathf.Max(t1, t2);

        if (timeToHit < 0f)
        {
            // Все варианты отрицательны — значит цель уже ушла слишком далеко
            return enemyPos;
        }

        Vector2 predictedPosition = enemyPos + enemyVelocity * timeToHit;
        return predictedPosition;
    }
}