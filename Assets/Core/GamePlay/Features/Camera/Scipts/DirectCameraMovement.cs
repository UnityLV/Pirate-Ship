using UnityEngine;

/// <summary>
/// Bullet-hell direct-mode camera with per-axis SmoothDamp dead-zone and optional edge recenter.
/// - Inside the inner dead zone (green gizmo): camera is 100% locked still for clean dodging.
/// - Between inner dead zone and outer edge: smooth, stutter-free overflow push on that axis only.
/// - Past the outer trigger (yellow gizmo): smooth one-shot recenter glide for look-ahead when travelling.
/// </summary>
public class DirectCameraMovement : MonoBehaviour
{
    [Header("Dead Zone (Screen Ratio)")]
    [Tooltip("Считать зоны как доли от полуширины/полувысоты экрана (одинаково удобно на любом аспекте)")]
    public bool useRatioDeadZone = true;
    [Range(0.1f, 0.9f), Tooltip("Внутренняя зона покоя по X (доля от полуширины экрана)")]
    public float deadZoneRatioX = 0.55f;
    [Range(0.1f, 0.9f), Tooltip("Внутренняя зона покоя по Y (доля от полувысоты экрана)")]
    public float deadZoneRatioY = 0.55f;

    [Header("Legacy World Dead Zone (if Ratio Off)")]
    [Min(0f)] public float deadEdge = 5f;
    [Min(0f)] public float deadEdgeY = 0f;

    [Header("Follow (SmoothDamp)")]
    [Min(0.01f), Tooltip("Время сглаживания по X (меньше = резче, больше = плавнее)")]
    public float smoothTimeX = 0.16f;
    [Min(0.01f), Tooltip("Время сглаживания по Y (обычно чуть выше X для спокойной вертикали)")]
    public float smoothTimeY = 0.22f;
    [Min(0f), Tooltip("Максимальная скорость камеры в юнитах/сек (0 = без лимита)")]
    public float maxPanSpeed = 30f;

    [Header("Edge Recenter (Look-Ahead)")]
    [Tooltip("Плавный довод камеры вперёд, если крестик дошёл до самого края экрана")]
    public bool enableEdgeRecenter = true;
    [Range(0.5f, 1f), Tooltip("Внешний порог запуска довода (доля от полуразмера экрана)")]
    public float recenterTriggerRatio = 0.85f;
    [Range(0f, 0.5f), Tooltip("Где оставить крестик относительно центра после довода (оставляет обзор вперёд)")]
    public float recenterSettleRatio = 0.25f;
    [Min(0.01f), Tooltip("Время плавного довода при переезде к краю")]
    public float recenterSmoothTime = 0.35f;

    [Header("Legacy (Unused if SmoothDamp)")]
    [HideInInspector] public float LerpSpeed = 4f;
    [HideInInspector] public Vector3 cameraSize;

    [Header("Debug")]
    [SerializeField] private bool drawDebugGizmos = true;

    private struct AxisState
    {
        public float velocity;
        public bool isRecentering;
        public float recenterTarget;
        public float recenterDirection;
        public float lastDest;

        public void Reset()
        {
            velocity = 0f;
            isRecentering = false;
            recenterTarget = 0f;
            recenterDirection = 0f;
            lastDest = 0f;
        }
    }

    private AxisState stateX;
    private AxisState stateY;
    private bool hasLastDest;
    private Vector3 lastShakeOffset;

    private void Awake()
    {
        UpdateCameraSize(Camera.main);
    }

    private void OnDisable()
    {
        stateX.Reset();
        stateY.Reset();
        hasLastDest = false;
        lastShakeOffset = Vector3.zero;
    }

    private void UpdateCameraSize(Camera cam)
    {
        if (cam == null) return;
        float height = cam.orthographicSize * 2f;
        float width = height * cam.aspect;
        cameraSize = new Vector3(width, height, 0f);
    }

    private void GetDeadZoneHalfExtents(Camera cam, out float halfDeadX, out float halfDeadY, out float halfOuterX, out float halfOuterY)
    {
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        if (useRatioDeadZone)
        {
            halfDeadX = halfWidth * deadZoneRatioX;
            halfDeadY = halfHeight * deadZoneRatioY;
        }
        else
        {
            float padY = deadEdgeY > 0f ? deadEdgeY : deadEdge;
            halfDeadX = Mathf.Max(0f, halfWidth - deadEdge * 0.5f);
            halfDeadY = Mathf.Max(0f, halfHeight - padY * 0.5f);
        }

        halfOuterX = Mathf.Max(halfDeadX, halfWidth * recenterTriggerRatio);
        halfOuterY = Mathf.Max(halfDeadY, halfHeight * recenterTriggerRatio);
    }

    private float SolveAxis(
        float camCoord,
        float destCoord,
        float halfExtent,
        float halfDead,
        float halfOuter,
        float followSmoothTime,
        float maxSpeed,
        ref AxisState state,
        float dt)
    {
        float destDelta = hasLastDest ? (destCoord - state.lastDest) : 0f;
        state.lastDest = destCoord;

        float offset = destCoord - camCoord;
        float absOffset = Mathf.Abs(offset);

        // Start a one-shot look-ahead recenter when deliberately pushed to the outer screen edge.
        if (enableEdgeRecenter && !state.isRecentering && absOffset >= halfOuter)
        {
            float dir = Mathf.Sign(offset);
            bool pushingOutward = destDelta * dir >= -0.0005f;
            if (pushingOutward)
            {
                state.isRecentering = true;
                state.recenterDirection = dir;
                float settleOffset = halfExtent * Mathf.Clamp(recenterSettleRatio, 0f, 0.5f);
                state.recenterTarget = destCoord - dir * settleOffset;
            }
        }

        // Cancel recenter immediately if the player pulls back to dodge in the opposite direction.
        if (state.isRecentering)
        {
            const float reverseCancelThreshold = 0.02f;
            if (destDelta * state.recenterDirection < -reverseCancelThreshold)
            {
                state.isRecentering = false;
                state.velocity = 0f;
            }
            else
            {
                // Keep target ahead if the player continues pushing outward past the outer trigger.
                if (absOffset >= halfOuter)
                {
                    float settleOffset = halfExtent * Mathf.Clamp(recenterSettleRatio, 0f, 0.5f);
                    float pushedTarget = destCoord - state.recenterDirection * settleOffset;
                    if ((pushedTarget - state.recenterTarget) * state.recenterDirection > 0f)
                    {
                        state.recenterTarget = pushedTarget;
                    }
                }

                float next = Mathf.SmoothDamp(
                    camCoord,
                    state.recenterTarget,
                    ref state.velocity,
                    recenterSmoothTime,
                    maxSpeed,
                    dt);

                if (Mathf.Abs(state.recenterTarget - next) <= 0.01f && Mathf.Abs(state.velocity) <= 0.05f)
                {
                    state.isRecentering = false;
                    state.velocity = 0f;
                    return state.recenterTarget;
                }

                return next;
            }
        }

        // Inner dead zone: completely locked still so bullet-hell dodging never shakes the frame.
        if (absOffset <= halfDead)
        {
            state.velocity = 0f;
            return camCoord;
        }

        // Smooth border push: target only pulls enough to keep X on the dead-zone border (zero stutter).
        float targetCoord = destCoord - Mathf.Sign(offset) * halfDead;
        return Mathf.SmoothDamp(
            camCoord,
            targetCoord,
            ref state.velocity,
            followSmoothTime,
            maxSpeed,
            dt);
    }

    private void LateUpdate()
    {
        Camera cam = Camera.main;
        if (player == null || cam == null || moveSystem == null)
        {
            return;
        }

        float dt = Time.deltaTime;
        if (dt <= 0f)
        {
            return;
        }

        UpdateCameraSize(cam);
        GetDeadZoneHalfExtents(cam, out float halfDeadX, out float halfDeadY, out float halfOuterX, out float halfOuterY);

        Transform cameraTransform = cam.transform;
        Vector3 currentBasePos = cameraTransform.position - lastShakeOffset;
        Vector3 dest = moveSystem.DestanationPosition;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        float maxSpeed = maxPanSpeed > 0f ? maxPanSpeed : Mathf.Infinity;

        Vector3 nextPos = currentBasePos;
        nextPos.x = SolveAxis(currentBasePos.x, dest.x, halfWidth, halfDeadX, halfOuterX, smoothTimeX, maxSpeed, ref stateX, dt);
        nextPos.y = SolveAxis(currentBasePos.y, dest.y, halfHeight, halfDeadY, halfOuterY, smoothTimeY, maxSpeed, ref stateY, dt);
        hasLastDest = true;

        if (gameBounds != null)
        {
            float minX = gameBounds.minX + halfWidth;
            float maxX = gameBounds.maxX - halfWidth;
            float minY = gameBounds.minY + halfHeight;
            float maxY = gameBounds.maxY - halfHeight;

            float clampedX = minX <= maxX ? Mathf.Clamp(nextPos.x, minX, maxX) : (gameBounds.minX + gameBounds.maxX) * 0.5f;
            float clampedY = minY <= maxY ? Mathf.Clamp(nextPos.y, minY, maxY) : (gameBounds.minY + gameBounds.maxY) * 0.5f;

            if (!Mathf.Approximately(clampedX, nextPos.x))
            {
                stateX.velocity = 0f;
                stateX.isRecentering = false;
            }
            if (!Mathf.Approximately(clampedY, nextPos.y))
            {
                stateY.velocity = 0f;
                stateY.isRecentering = false;
            }

            nextPos.x = clampedX;
            nextPos.y = clampedY;
        }

        cameraMoveDelta = nextPos - currentBasePos;
        lastShakeOffset = cameraShake != null ? cameraShake.GetShakeOffset() : Vector3.zero;
        cameraTransform.position = nextPos + lastShakeOffset;
    }

    private void OnDrawGizmos()
    {
        if (!drawDebugGizmos) return;
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 center = cam.transform.position;
        center.z = 0f;
        GetDeadZoneHalfExtents(cam, out float halfDeadX, out float halfDeadY, out float halfOuterX, out float halfOuterY);

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(center, new Vector3(halfDeadX * 2f, halfDeadY * 2f, 0f));

        if (enableEdgeRecenter)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(center, new Vector3(halfOuterX * 2f, halfOuterY * 2f, 0f));
        }

        if (player != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(player.position, 0.15f);
        }

        if (Application.isPlaying && moveSystem != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(moveSystem.DestanationPosition, 0.15f);
        }
    }
}
