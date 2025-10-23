using System;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;

public class FlashingAnimation : MonoBehaviour
{
    public float animationTime = 0.5f;
    public float flashTime = 0.5f;
    public int flashCount = 3;
    public Sprite flashingSprite;
    public SpriteRenderer renderer;
    private bool isAnimating;

    private void OnValidate()
    {
        animationTime = flashTime * flashCount;
    }

    private void OnDisable()
    {
        isAnimating = false;
    }


    [Button]
    public async void Flash()
    {
        if (isAnimating)
        {
            return;
        }

        isAnimating = true;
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
        finally
        {
            isAnimating = false;
        }
    }
}