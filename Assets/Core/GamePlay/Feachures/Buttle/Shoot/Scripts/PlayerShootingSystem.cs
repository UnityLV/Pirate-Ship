using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class PlayerShootingSystem : MonoBehaviour
{
    public float FireRate;

    private float fireCooldown;
    private List<PlayerBallsSpawner> activeSpawners = new();

    private void Awake()
    {
        playerShootingSystem = this;
    }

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

        fireCooldown -= Time.deltaTime * FireRate;
        if (fireCooldown <= 0)
        {
            Vector2 direction = GetNearestVisibleEnemyDirection(out Enemy enemy);
            if (enemy == null)
            {
                fireCooldown = 2;
                return;
            }
            
            shootingRotator.SetDirection(direction);//set direction to root of all spawners
            
            foreach (var spawner in activeSpawners)
            {
                spawner.Spawn();
            }

            fireCooldown = 1;
        }
    }

    private Vector2 GetNearestVisibleEnemyDirection(out Enemy enemyNearest)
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
        return nearestEnemyPosition - (Vector2)playerPosition;
    }
}