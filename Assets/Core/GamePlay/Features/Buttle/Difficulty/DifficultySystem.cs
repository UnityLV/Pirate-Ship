using System;
using UnityEngine;

/// <summary>
/// base on what boss is defeated and how much is to next boss,
/// calculate what components shood be enable to match difficulty
/// </summary>
public class DifficultySystem : MonoBehaviour
{
    public DifficultyComponent[] components;

    [Header("1.5 = means we killed 1 boss and halfway to next boss")]
    public float value;

    private void Awake()
    {
        InvokeRepeating(nameof(Tick), 1, 5f);
    }

    private void Start()
    {
        Tick();
    }

    private void Tick()
    {
        value = CalculateDifficultyValue();
        for (int i = 0; i < components.Length; i++)
        {
            components[i].spanwer.canSpawnFromDifficulty = components[i].difficulty <= value;
        }
    }

    private float CalculateDifficultyValue()
    {
        float progress = 0;

        //add passed bosses (use monotonic SpawnedBossCount instead of wrapped nextBossIndex)
        int spawnedCount = bossSpawner != null ? bossSpawner.SpawnedBossCount : 0;
        progress += Boss.Current != null ? Mathf.Max(0, spawnedCount - 1) : spawnedCount;

        if (Boss.Current == null)
        {
            //add progress for next boss
            progress += bossTimer.ProgressNormalized; //how much for next boss
        }

        return progress;
    }


    [Serializable]
    public class DifficultyComponent
    {
        public string name;
        public float difficulty;
        public EnemySpawner spanwer;
    }
}