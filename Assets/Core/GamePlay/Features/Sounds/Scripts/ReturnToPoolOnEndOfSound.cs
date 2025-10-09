using Cysharp.Threading.Tasks;
using UnityEngine;

[RequireComponent(typeof(Poolable))]
[RequireComponent(typeof(AudioSource))]
public class ReturnToPoolOnEndOfSound : MonoBehaviour
{
    public Poolable poolable;
    public AudioSource Source;
    private int version;
    private async void OnEnable()
    {
        version = poolable.version;
        await UniTask.WaitForSeconds(Source.clip.length, cancellationToken: destroyCancellationToken);
        if (version == poolable.version)
        {
            poolable.ReturnToPool();
        }
    }
}