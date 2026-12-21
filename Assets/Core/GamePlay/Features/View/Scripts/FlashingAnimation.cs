using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;

/// <summary>
/// alternates sprite with flashingSprite and restores original on finish/cancel/disable
/// </summary>
public class FlashingAnimation : MonoBehaviour
{
    public float animationTime = 0.5f;
    public float flashTime = 0.5f;
    public int flashCount = 3;
    public Sprite flashingSprite;
    public SpriteRenderer renderer;
    private bool isAnimating;
    private Sprite originalSprite;
    private CancellationTokenSource flashCts;

    private void OnValidate()
    {
        animationTime = flashTime * flashCount;
    }

    private void OnDisable()
    {
        CancelFlash();
    }

    private void OnDestroy()
    {
        CancelFlash();
    }

    private void CancelFlash()
    {
        if (flashCts != null)
        {
            flashCts.Cancel();
            flashCts.Dispose();
            flashCts = null;
        }

        if (isAnimating && renderer != null && originalSprite != null)
        {
            renderer.sprite = originalSprite;
        }
        isAnimating = false;
    }

    [Button]
    public void Flash()
    {
        if (isAnimating || renderer == null)
        {
            return;
        }

        isAnimating = true;
        originalSprite = renderer.sprite;
        flashCts = new CancellationTokenSource();
        FlashAsync(flashCts.Token).Forget();
    }

    private async UniTaskVoid FlashAsync(CancellationToken token)
    {
        try
        {
            for (int i = 0; i < flashCount; i++)
            {
                renderer.sprite = flashingSprite;
                await UniTask.WaitForSeconds(flashTime / 2f, cancellationToken: token);
                renderer.sprite = originalSprite;
                await UniTask.WaitForSeconds(flashTime / 2f, cancellationToken: token);
            }
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            if (renderer != null && originalSprite != null)
            {
                renderer.sprite = originalSprite;
            }
            isAnimating = false;
        }
    }
}