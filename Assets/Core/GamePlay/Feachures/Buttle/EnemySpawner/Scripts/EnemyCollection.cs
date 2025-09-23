using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCollection : MonoBehaviour
{
    public List<Enemy> enemies = new List<Enemy>();
    public int Count  => enemies.Count;

    private void Awake()
    {
        enemyCollection = this;
    }

    public void FuckMe(Enemy enemy)
    {
        enemies.Add(enemy);
    }

    public void ForgetMe(Enemy enemy)
    {
        enemies.Remove(enemy);
    }
    
    public static implicit operator List<Enemy>(EnemyCollection collection)
    {
        return collection.enemies;
    }

}