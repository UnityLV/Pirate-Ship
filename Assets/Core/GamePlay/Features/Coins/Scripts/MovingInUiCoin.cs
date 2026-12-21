using System;
using System.Threading;
using Core.GamePlay.Features.Tools.Scripts;
using Cysharp.Threading.Tasks;
using UnityEngine;


//move to ui element with money and disable
public class MovingInUiCoin : MonoBehaviour
{
    private Vector3 targetLocalPos;
    private bool initialized;
    private CancellationTokenSource enableCts;
    private float speed => 3950;

    private void Awake()
    {
        Event.EnteringMenu += DisableMy;
    }

    private void OnDestroy()
    {
        Event.EnteringMenu -= DisableMy;
        CancelPending();
    }

    private void OnEnable()
    {
        initialized = false;
        CancelPending();
        enableCts = new CancellationTokenSource();
        InitTargetAsync(enableCts.Token).Forget();
    }

    private void OnDisable()
    {
        initialized = false;
        CancelPending();
    }

    // waits one frame so spawn and ui positions are settled
    private async UniTaskVoid InitTargetAsync(CancellationToken token)
    {
        bool canceled = await UniTask.NextFrame(cancellationToken: token).SuppressCancellationThrow();
        if (canceled || this == null || !isActiveAndEnabled || moneyText == null || moneyText.transform.parent == null)
        {
            return;
        }

        targetLocalPos = transform.parent != null
            ? transform.parent.InverseTransformPoint(moneyText.transform.parent.position)
            : moneyText.transform.parent.localPosition;
        targetLocalPos.z = transform.localPosition.z;
        initialized = true;
    }

    private void Update()
    {
        if (!initialized) return;

        float step = Time.deltaTime * speed;
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetLocalPos, step);
        if (((Vector2)(transform.localPosition - targetLocalPos)).sqrMagnitude <= 1f)
        {
            DisableMy();
        }
    }

    private void CancelPending()
    {
        if (enableCts == null) return;
        enableCts.Cancel();
        enableCts.Dispose();
        enableCts = null;
    }

    private void DisableMy()
    {
        this.Disable();
    }
}