using System;
using System.Collections.Generic;
using System.Threading;
using Core.GamePlay.Features.Tools.Scripts;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class MovingInUiHeart : MonoBehaviour
{
    private float speed => 2750;
    private Vector3 endPos;
    private float initialDistance;
    private float arcAmplitude;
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
        initialDistance = 0f;
        CancelPending();
        enableCts = new CancellationTokenSource();
        InitTargetAsync(enableCts.Token).Forget();
    }

    private async UniTaskVoid InitTargetAsync(CancellationToken token)
    {
        bool canceled = await UniTask.NextFrame(cancellationToken: token).SuppressCancellationThrow();
        if (canceled || this == null || !isActiveAndEnabled || healAnimation == null)
        {
            return;
        }

        endPos = (Vector2)healAnimation.GetEmptyHeartPosition();
        initialDistance = ((Vector2)transform.localPosition - (Vector2)endPos).magnitude;
        if (initialDistance <= 0.001f)
        {
            ArriveAndHeal();
            return;
        }

        arcAmplitude = Mathf.Min(initialDistance * 0.35f, 300f);
        initialized = true;
    }

    private void Update()
    {
        if (!initialized)
        {
            return;
        }

        Vector2 toEnd = (Vector2)endPos - (Vector2)transform.localPosition;
        float currentDistance = toEnd.magnitude;
        float progress = 1f - Mathf.Clamp01(currentDistance / initialDistance);
        // Smooth bell curve: 0 at start and end, 1 in the middle
        float arc = 4f * progress * (1f - progress);

        Vector2 offset = Vector2.Perpendicular(toEnd).normalized * (-arc * arcAmplitude);
        offset.x *= 2f;

        transform.localPosition = Vector3.MoveTowards(transform.localPosition, endPos + (Vector3)offset, Time.deltaTime * speed);
        if (((Vector2)transform.localPosition - (Vector2)endPos).sqrMagnitude <= 4f)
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