using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// hides child UI graphics for 10 frames after enable before showing them
/// </summary>
public class EnableGraphicsWithDelay : MonoBehaviour
{
    private Graphic[] allGraphics;
    private CancellationTokenSource enableCts;

    private void Awake()
    {
        allGraphics = GetComponentsInChildren<Graphic>(true);
        SetGraphicsEnabled(false);
    }

    private void OnEnable()
    {
        CancelPending();
        enableCts = new CancellationTokenSource();
        EnableAfterDelayAsync(enableCts.Token).Forget();
    }

    private async UniTaskVoid EnableAfterDelayAsync(CancellationToken token)
    {
        try
        {
            SetGraphicsEnabled(false);
            bool canceled = await UniTask.DelayFrame(10, cancellationToken: token).SuppressCancellationThrow();
            if (canceled || this == null || !isActiveAndEnabled) return;
            SetGraphicsEnabled(true);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    private void OnDisable()
    {
        CancelPending();
        SetGraphicsEnabled(false);
    }

    private void CancelPending()
    {
        if (enableCts == null) return;
        enableCts.Cancel();
        enableCts.Dispose();
        enableCts = null;
    }

    private void SetGraphicsEnabled(bool value)
    {
        if (allGraphics == null) return;
        for (int i = 0; i < allGraphics.Length; i++)
        {
            if (allGraphics[i] != null)
            {
                allGraphics[i].enabled = value;
            }
        }
    }
}
