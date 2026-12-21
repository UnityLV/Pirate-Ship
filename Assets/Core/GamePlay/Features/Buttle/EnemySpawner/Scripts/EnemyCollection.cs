using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// live list of active enemies for targeting and spawn caps
/// </summary>
public class EnemyCollection : MonoBehaviour, IEnumerable<Enemy>
{
    [SerializeField] private List<Enemy> enemies = new List<Enemy>();
    public int Count => enemies.Count;

    public void FuckMe(Enemy enemy)
    {
        enemies.Add(enemy);
    }

    public void ForgetMe(Enemy enemy)
    {
        enemies.Remove(enemy);
    }

    public List<Enemy>.Enumerator GetEnumerator()
    {
        return enemies.GetEnumerator();
    }

    IEnumerator<Enemy> IEnumerable<Enemy>.GetEnumerator()
    {
        return enemies.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return enemies.GetEnumerator();
    }
}