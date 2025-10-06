
using System;
using UnityEngine;

public class PlayerBallsSpawner : MonoBehaviour
{
    public Poolable prefab;

    public static float BulletSpeed = 25;
    
    

    // private void OnValidate()
    // {
    //     string[] guids = AssetDatabase.FindAssets(gameObject.name.Substring(0, 20));
    //     foreach (Poolable prefab in guids.Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Poolable>))
    //     {
    //         if (prefab.gameObject.name.StartsWith(gameObject.name.Substring(0,10)))
    //         {
    //             this.prefab = prefab;
    //         }
    //     }
    // }

    private void OnDrawGizmos()
    {
        if (prefab != null)
        {
            gameObject.name = $"{prefab.name,-20} x= {transform.localPosition.x,-5} y= {transform.localPosition.y}" ; 
        }
    }

    private void Awake()
    {
        //preheat pool
    }

    private void OnEnable()
    {
        playerShootingSystem.StartMe(this);
    }

    private void OnDisable()
    {
        playerShootingSystem?.Forget(this);
    }

    public void Spawn()
    {
        Vector2 toEnemyDirection = transform.right;
        BallMovement bullet = prefab.GetFromPool(
            transform.position + (Vector3)(toEnemyDirection.normalized)).GetComponentCached<BallMovement>();
        bullet.direction = toEnemyDirection.normalized * BulletSpeed;
    }
}