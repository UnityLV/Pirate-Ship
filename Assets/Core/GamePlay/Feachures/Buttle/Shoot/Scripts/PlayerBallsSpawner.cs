using System;
using UnityEngine;

public class PlayerBallsSpawner : MonoBehaviour
{
    public BallMovement prefab;

    public static float BulletSpeed = 20;

    private void OnDrawGizmos()
    {
        if (prefab != null)
        {
            gameObject.name = $"{prefab.name,-20} x= {transform.localPosition.x,-5} y= {transform.localPosition.y}" ; 
        }
    }

    private async void OnEnable()
    {
        while (playerShootingSystem == null) await Awaitable.NextFrameAsync();
        playerShootingSystem.StartMe(this);
    }

    private void OnDisable()
    {
        playerShootingSystem?.Forget(this);
    }

    public void Spawn()
    {
        Vector2 toEnemyDirection = transform.right;
        BallMovement bullet = Instantiate(prefab,
            transform.position + (Vector3)(toEnemyDirection.normalized), Quaternion.identity);
        Destroy(bullet.gameObject, 2f);
        bullet.direction = toEnemyDirection.normalized * BulletSpeed;
    }
}