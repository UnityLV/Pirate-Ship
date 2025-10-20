using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

public class SpawnBossOnDead : MonoBehaviour, IDeadCallbackReceiver
{
    public float delay;
    public Boss prefab;
    public UnityEvent onSpawn;
    public async void OnDead()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: destroyCancellationToken);
        Boss boss = Instantiate(prefab, transform.position, Quaternion.identity);

        boss.LinkBossHealthToBossProgressSlider();
        onSpawn.Invoke();
    }
}