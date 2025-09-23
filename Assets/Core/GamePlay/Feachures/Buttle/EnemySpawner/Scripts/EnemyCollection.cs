using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCollection : MonoBehaviour , IEnumerable<Enemy>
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

    public IEnumerator<Enemy> GetEnumerator()
    {
        return enemies.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}