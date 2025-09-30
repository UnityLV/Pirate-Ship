using System;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;

public class FlashingAnimation : MonoBehaviour
{
    public float animationTime = 0.5f;
    public float flashTime = 0.5f;
    public int flashCount = 3;
    public Sprite flashingSprite;
    public SpriteRenderer renderer;

    private void OnValidate()
    {
        animationTime = flashTime * flashCount;
    }
    

    [Button]
    public async void Flash()
    {
        try
        {
            Sprite originalSprite = renderer.sprite;
            for (int i = 0; i < flashCount; i++)
            {
                renderer.sprite = flashingSprite;
                await UniTask.WaitForSeconds(flashTime / 2, cancellationToken: destroyCancellationToken);
                renderer.sprite = originalSprite;
                await UniTask.WaitForSeconds(flashTime / 2, cancellationToken: destroyCancellationToken);
            }
        }
        catch (OperationCanceledException e)
        {
            // ignore
        }
    }
}