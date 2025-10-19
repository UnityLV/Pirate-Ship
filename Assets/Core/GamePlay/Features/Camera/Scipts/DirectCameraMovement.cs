using System;
using Unity.Mathematics;
using UnityEngine;

//автоматич переключаться в режам дальнего виденья когда X на границе экррана
public class DirectCameraMovement : MonoBehaviour
{
    public CameraShake cameraShake;
    public float deadEdge;
    public float LerpSpeed = 5f;
    public float moveAheadDistance = 1;
    public float moveAheadBlend = 1;

    private Vector3 aheadDirection;

    public Vector3 cameraSize = new(Camera.main.orthographicSize * 2 * Camera.main.aspect,
        Camera.main.orthographicSize * 2, 999);

    private bool insideScreenLastTime;
    private Vector3 additionalDelta;
    private Vector3 originalAdditionalDelta;
    private float additionalDeltaT;

    private void Awake()
    {
        cameraSize = new(Camera.main.orthographicSize * 2 * Camera.main.aspect, Camera.main.orthographicSize * 2, 999);
    }

    private void LateUpdate()
    {
        if (player == null || Camera.main == null)
        {
            return;
        }

        Transform cameraTransform = Camera.main.transform;

        Vector2 toPlayer = player.transform.position - cameraTransform.position;
        Vector2 fromPlayer = cameraTransform.position - player.transform.position;
        Vector3 destanationPosition = moveSystem.DestanationPosition;

        // Calculate the new target position for the camera

        Vector3 targetPosition = destanationPosition;
        targetPosition.z = cameraTransform.position.z;


        Vector3 aheadPosition = playerRB.linearVelocity;
        aheadDirection = Vector3.Lerp(aheadDirection, aheadPosition, Time.deltaTime * moveAheadBlend);
        Vector3 aheadOffcet = aheadDirection * moveAheadDistance;

        // Рассчитываем разницу между позицией игрока и камерой (с учётом Offset)
        Vector2 delta = (Vector2)((Vector3)destanationPosition - cameraTransform.position);
        var cameraBounds = new Bounds(transform.position, cameraSize - new Vector3(1, 1, 0) * deadEdge);
        bool insideScreen = cameraBounds.Contains(destanationPosition);
        bool playerInsideScreen = cameraBounds.Contains(player.position);
        Debug.Log(insideScreen);
        if (insideScreen)
        {
            targetPosition.x = cameraTransform.position.x;
        }
        else
        {
        }

        if (insideScreen)
        {
            targetPosition.y = cameraTransform.position.y;
        }
        else
        {
        }

        if (insideScreen == false && insideScreenLastTime)
        {
            Vector2 fromCenterToDestanation = destanationPosition - transform.position;
            Vector2 fromPlayerToDestanation = moveSystem.ToDestanation;
            float minMag = 20;
            if (fromPlayerToDestanation.magnitude < minMag)
            {
                fromPlayerToDestanation = fromPlayerToDestanation.normalized * minMag;
            }

            originalAdditionalDelta = (playerInsideScreen ? fromPlayerToDestanation : fromCenterToDestanation) * (0.5f);
            additionalDelta = originalAdditionalDelta;
            additionalDeltaT = 0;
        }
        else
        {
            if (insideScreen && additionalDeltaT < 1)
            {
                additionalDelta = Vector3.Lerp(originalAdditionalDelta, Vector3.zero, additionalDeltaT += Time.deltaTime * 2);
            }
        }

        targetPosition += additionalDelta;
        // Interpolate the camera towards the target position
        Vector3 lerpedPosition = Vector3.Lerp(cameraTransform.position, targetPosition, Time.deltaTime * LerpSpeed);

        // Get the camera's half-size to calculate the correct clamping boundaries
        Camera cam = Camera.main;
        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;
        // Clamp the lerped position within the background boundaries
        lerpedPosition.x = Mathf.Clamp(lerpedPosition.x, gameBounds.minX + camWidth, gameBounds.maxX - camWidth);
        lerpedPosition.y = Mathf.Clamp(lerpedPosition.y, gameBounds.minY + camHeight, gameBounds.maxY - camHeight);

        // Apply the final position to the camera
        cameraTransform.position = lerpedPosition + (Vector3)cameraShake.GetShakeOffset();
        insideScreenLastTime = insideScreen;
    }

    private void OnDrawGizmos()
    {
        if (Camera.main == null || player == null)
            return;

        Transform cam = Camera.main.transform;

        // Центр зоны рассчитывается с учётом смещения Offset
        Vector3 center = player.transform.position;

        // Гизмо для Offset
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(player.transform.position, center);
        Gizmos.DrawSphere(center, 0.1f);
    }
}


// using System;
// using DG.Tweening;
// using DG.Tweening.Core;
// using DG.Tweening.Plugins.Options;
// using Unity.VisualScripting;
// using UnityEngine;
// using UnityHFSM;
// using State = UnityHFSM.State;
// using StateMachine = UnityHFSM.StateMachine;
//
//
// /// <summary>
// /// Правила работы камеры:
// /// 1. Есть мёртвая зона в центре экрана. Пока "точка интереса" находится внутри неё, камера не двигается.
// /// 2. Камера смещается, чтобы показать, куда движется игрок с овершутом
// /// 3. Игрок всегда остаётся в кадре, камера не может уехать слишком далеко.
// /// 4. Все параметры (размер мёртвой зоны, смещение, скорость) настраиваются в инспекторе.
// /// </summary>
// public class PirateCamera : MonoBehaviour
// {
//     private bool containsDestanationLastFrame;
//     public float defaultMoveSpeed;
//     public float currentMoveSpeed;
//     public float slowDownSpeed;
//
//     public Vector2 currentMoveDelta;
//     private float additionalMove;
//
//     private StateMachine sm;
//
//     private readonly Vector3 cameraSize = new Vector3(Camera.main.orthographicSize * 2 * Camera.main.aspect,
//         Camera.main.orthographicSize * 2, 999);
//
//     private bool containsDest;
//
//     private void Awake()
//     {
//         sm = new StateMachine();
//         sm.AddState(nameof(DeadZoneState), new DeadZoneState());
//         sm.AddState(nameof(JumpStartState), new JumpStartState());
//         sm.AddState(nameof(JumpEndState), new JumpEndState());
//         sm.AddState(nameof(MoveToTargetState), new MoveToTargetState());
//
//         sm.AddTransitionFromAny(nameof(JumpStartState), _ => !containsDest);
//         sm.AddTransition(nameof(JumpStartState), nameof(JumpEndState),_ => containsDest);
//         sm.AddTransition(nameof(JumpEndState), nameof(MoveToTargetState));
//         sm.AddTransition(nameof(MoveToTargetState), nameof(DeadZoneState), _ => containsDest);
//         
//         sm.Init();
//     }
//
//     private void LateUpdate()
//     {
//         Vector2 playerPosition = player.position;
//         Vector2 destanationPosition = moveSystem.DestanationPosition;
//         Vector2 moveDelta = Vector2.zero;
//
//         containsDest = new Bounds(transform.position, cameraSize - new Vector3(1, 1) * 2).Contains(destanationPosition);
//         
//         sm.OnLogic();
//         name = sm.ActiveStateName;
//     }
//
//     private void OnDisable()
//     {
//         sm.OnExit();
//     }
// }
//
//
// public class DeadZoneState : State
// {
// }
//
// public class JumpStartState : State
// {
//     public static float targetVelocity;
//     public static float currentVelocity;
//     private TweenerCore<float, float, FloatOptions> tween;
//
//     public JumpStartState() : base(needsExitTime: true)
//     {
//     }
//
//     public override void OnEnter()
//     {
//         currentVelocity = 0;
//         targetVelocity = moveSystem.ToDestanation.magnitude;
//         tween = DOTween.To(() => currentVelocity, v => currentVelocity = v, targetVelocity, 1).SetEase(Ease.Linear);
//     }
//
//     public override void OnLogic()
//     {
//         currentVelocity = Mathf.Lerp()
//         camera.transform.position += moveSystem.ToDestanation.normalized * Time.deltaTime * currentVelocity;
//
//         if (currentVelocity >= targetVelocity)
//         {
//             fsm.StateCanExit();
//         }
//     }
//
//     public override void OnExit()
//     {
//         tween.Kill();
//     }
// }
//
// public class JumpEndState : State
// {
//     private float targetVelocity;
//     private float currentVelocity;
//     private TweenerCore<float, float, FloatOptions> tween;
//
//     public JumpEndState() : base(needsExitTime: true)
//     {
//     }
//
//     public override void OnEnter()
//     {
//         currentVelocity = JumpStartState.targetVelocity;
//         targetVelocity = MoveToTargetState.moveSpeed;
//         tween = DOTween.To(() => currentVelocity, v => currentVelocity = v, targetVelocity, 1).SetEase(Ease.Linear);
//     }
//
//     public override void OnLogic()
//     {
//         camera.transform.position += moveSystem.ToDestanation.normalized * Time.deltaTime * currentVelocity;
//
//         if (currentVelocity >= targetVelocity)
//         {
//             fsm.StateCanExit();
//         }
//     }
//
//     public override void OnExit()
//     {
//         tween.Kill();
//     }
// }
//
// public class MoveToTargetState : State
// {
//     public static float moveSpeed = 5;
//
//     public override void OnLogic()
//     {
//         Vector2 moveDirection = moveSystem.DestanationPosition - player.position;
//         camera.transform.position += (Vector3)(moveDirection) * Time.deltaTime;
//     }
// }