using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// spawns another boss after a delay when this one dies, and links its hp bar
/// </summary>
public class SpawnBossOnDead : MonoBehaviour, IDeadCallbackReceiver
{
    public float delay;
    public Boss prefab;
    public UnityEvent onSpawn;
    public async void OnDead()
    {
        Event.BossFakeOutEnding?.Invoke();
        await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: destroyCancellationToken);
        Boss boss = Instantiate(prefab, transform.position, Quaternion.identity);
        // Apply the same NG+ loop HP scaling used by BossSpawner so Boss 3.1 scales alongside Boss 3
        if (boss != null && bossSpawner != null && bossSpawner.CurrentLoop > 1 && boss.TryGetComponent(out Health health))
        {
            float hpMultiplier = 1f + 0.25f * (bossSpawner.CurrentLoop - 1);
            health.ApplyMaxHealthMultiplier(hpMultiplier);
        }

        boss.LinkBossHealthToBossProgressSlider();
        onSpawn.Invoke();
    }
}