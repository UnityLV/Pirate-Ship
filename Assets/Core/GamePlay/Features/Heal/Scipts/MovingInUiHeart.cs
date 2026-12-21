using System;
using System.Collections.Generic;
using System.Threading;
using Core.GamePlay.Features.Tools.Scripts;
using Cysharp.Threading.Tasks;
using UnityEngine;

/// <summary>
/// flies a picked-up heart along an arc to the next empty UI slot, then heals 1 hp
/// </summary>
public class MovingInUiHeart : MonoBehaviour
{
    public float speed = 1750;
    private Vector3 startPos;
    private Vector3 endPos;
    private Vector2 arcOffset;
    private float duration;
    private float elapsed;
    private bool initialized;
    private CancellationTokenSource enableCts;
    public static readonly HashSet<MovingInUiHeart> active = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        active.Clear();
    }

    private void Awake()
    {
        Event.EnteringMenu += CancelMy;
        Event.PlayerDead += CancelMy;
    }

    private void OnEnable()
    {
        active.Add(this);
        initialized = false;
        elapsed = 0f;
        duration = 0f;
        CancelPending();
        enableCts = new CancellationTokenSource();
        InitTargetAsync(enableCts.Token).Forget();
    }

    // waits one frame so spawn and UI target positions are settled
    private async UniTaskVoid InitTargetAsync(CancellationToken token)
    {
        bool canceled = await UniTask.NextFrame(cancellationToken: token).SuppressCancellationThrow();
        if (canceled || this == null || !isActiveAndEnabled || healAnimation == null)
        {
            return;
        }

        startPos = transform.localPosition;
        Vector2 target = healAnimation.GetEmptyHeartPosition();
        endPos = new Vector3(target.x, target.y, startPos.z);

        Vector2 delta = (Vector2)endPos - (Vector2)startPos;
        float initialDistance = delta.magnitude;
        if (initialDistance <= 0.001f)
        {
            ArriveAndHeal();
            return;
        }

        float arcAmplitude = Mathf.Min(initialDistance * 0.35f, 300f);
        arcOffset = Vector2.Perpendicular(delta).normalized * -arcAmplitude;
        arcOffset.x *= 2f;
        duration = initialDistance / speed;
        elapsed = 0f;
        initialized = true;
    }

    private void Update()
    {
        if (!initialized)
        {
            return;
        }

        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);
        // Smooth bell curve: 0 at start and end, 1 in the middle
        float arc = 4f * t * (1f - t);

        Vector2 pos = Vector2.Lerp(startPos, endPos, t) + arcOffset * arc;
        transform.localPosition = new Vector3(pos.x, pos.y, startPos.z);
        if (t >= 1f)
        {
            ArriveAndHeal();
        }
    }

    private void OnDisable()
    {
        active.Remove(this);
        initialized = false;
        CancelPending();
    }

    private void OnDestroy()
    {
        Event.EnteringMenu -= CancelMy;
        Event.PlayerDead -= CancelMy;
        CancelPending();
    }

    private void CancelPending()
    {
        if (enableCts == null) return;
        enableCts.Cancel();
        enableCts.Dispose();
        enableCts = null;
    }

    private void CancelMy()
    {
        this.Disable();
    }

    private void ArriveAndHeal()
    {
        if (playerHelath != null)
        {
            playerHelath.Heal(1);
        }
        this.Disable();
    }
}