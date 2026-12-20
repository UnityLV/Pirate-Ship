using System;
using Unity.Mathematics;
using UnityEngine;

//автоматич переключаться в режам дальнего виденья когда X на границе экррана
public class DirectCameraMovement : MonoBehaviour
{
    public float deadEdge;
    public float LerpSpeed = 5f;


    public Vector3 cameraSize;

    private bool insideScreenLastTime;
    private Vector3 lerpedAdditionalDelta;
    private Vector3 additionalDelta;
    private Vector3 originalAdditionalDelta;
    private float additionalDeltaT;
    private Vector3 lastShakeOffset;

    private void Awake()
    {
        if (Camera.main != null)
        {
            cameraSize = new Vector3(Camera.main.orthographicSize * 2f * Camera.main.aspect, Camera.main.orthographicSize * 2f, 999f);
        }
    }

    private void OnDisable()
    {
        lastShakeOffset = Vector3.zero;
    }

    private void LateUpdate()
    {
        Camera cam = Camera.main;
        if (player == null || cam == null)
        {
            return;
        }

        Transform cameraTransform = cam.transform;
        Vector3 currentBasePos = cameraTransform.position - lastShakeOffset;

        Vector3 destanationPosition = moveSystem.DestanationPosition;
        Vector3 targetPosition = destanationPosition;
        targetPosition.z = currentBasePos.z;

        float deltaTime = Time.deltaTime;

        var cameraBounds = new Bounds(currentBasePos, cameraSize - new Vector3(1, 1, 0) * deadEdge);
        bool insideScreen = cameraBounds.Contains(destanationPosition);
        bool playerInsideScreen = cameraBounds.Contains(player.position);

        if (insideScreen)
        {
            targetPosition.x = currentBasePos.x;
            targetPosition.y = currentBasePos.y;
        }

        if (insideScreen == false && insideScreenLastTime)
        {
            Vector2 fromCenterToDestanation = destanationPosition - currentBasePos;
            Vector2 fromPlayerToDestanation = moveSystem.ToDestanation;

            float jumpScale = 2f;
            originalAdditionalDelta = (playerInsideScreen ? fromPlayerToDestanation : fromCenterToDestanation) * jumpScale;
            additionalDelta = originalAdditionalDelta;
            additionalDeltaT = 0f;
        }
        else if (insideScreen && additionalDeltaT < 1f)
        {
            additionalDelta = Vector3.Lerp(additionalDelta, Vector3.zero, additionalDeltaT += deltaTime * 0.1f);
        }

        targetPosition += lerpedAdditionalDelta = Vector3.Lerp(lerpedAdditionalDelta, additionalDelta, deltaTime * 5f);
        Vector3 lerpedPosition = Vector3.Lerp(currentBasePos, targetPosition, deltaTime * LerpSpeed);

        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;
        float minX = gameBounds.minX + camWidth;
        float maxX = gameBounds.maxX - camWidth;
        float minY = gameBounds.minY + camHeight;
        float maxY = gameBounds.maxY - camHeight;
        lerpedPosition.x = minX <= maxX ? Mathf.Clamp(lerpedPosition.x, minX, maxX) : (gameBounds.minX + gameBounds.maxX) * 0.5f;
        lerpedPosition.y = minY <= maxY ? Mathf.Clamp(lerpedPosition.y, minY, maxY) : (gameBounds.minY + gameBounds.maxY) * 0.5f;

        cameraMoveDelta = lerpedPosition - currentBasePos;
        lastShakeOffset = cameraShake != null ? cameraShake.GetShakeOffset() : Vector3.zero;
        cameraTransform.position = lerpedPosition + lastShakeOffset;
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