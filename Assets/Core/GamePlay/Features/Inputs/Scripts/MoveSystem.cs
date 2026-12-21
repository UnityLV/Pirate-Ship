using System;
using Core.GamePlay.Features.Tools.Scripts;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityHFSM;

public abstract class MoveState : State<MoveType>
{
    public abstract Vector2 Input { get; protected set; }
    public abstract Vector2 DestanationPosition { get; }

    public abstract void TempDisable(bool disable);

    public abstract void OnFixedLogic();
}

/// <summary>
/// joystick input mode: feeds smoothed input to player velocity and projects a look-ahead point
/// </summary>
public class JoystickMoveState : MoveState
{
    public override Vector2 Input { get; protected set; }

    public override Vector2 DestanationPosition => ((Input * ((velocity / 2) + 4)) + (Vector2)player.position);
    private float velocity;

    public override void OnEnter()
    {
        joystick.enabled = true;
        joysticCamera.enabled = true;
        directCamera.enabled = false;

        joystick.Enable();
    }

    public override void OnLogic()
    {
        Vector2 joystickInput = joystick.Input;
        Vector2 newInput = Vector2.zero;

        if (joystickInput == Vector2.zero)
        {
            //slow down with inertia (frame-rate independent)
            float blend = 1f - Mathf.Exp(-0.7f * Time.deltaTime);
            newInput = Vector3.Lerp(Input, Vector3.zero, blend);
        }
        else
        {
            newInput = joystickInput;
        }

        Input = newInput;

        //move X far from ship on speed increse
        float targetVelocity = playerRB.linearVelocity.magnitude;
        float velRate = targetVelocity >= velocity ? 1f : 3f;
        float velBlend = 1f - Mathf.Exp(-velRate * Time.deltaTime);
        velocity = Mathf.Lerp(velocity, targetVelocity, velBlend);
    }

    public override void TempDisable(bool disable)
    {
        joystick.gameObject.SetActive(!disable);
    }

    public override void OnFixedLogic()
    {
        float magnitude = playerMovement.speedCurve.Evaluate(Input.magnitude);
        playerRB.linearVelocity = Input.normalized * (playerMovement.FinalSpeed * magnitude);
    }

    public override void OnExit()
    {
        if (joystick != null)
        {
            joystick.enabled = false;
            joystick.Disable();
        }
        if (joysticCamera != null)
        {
            joysticCamera.enabled = false;
        }
    }
}

/// <summary>
/// drag-target mode: accumulates clamped world targetPosition from screen touch deltas
/// </summary>
public class DirectMoveState : MoveState
{
    public override Vector2 Input { get; protected set; }
    private Vector2 targetPosition;
    private Vector2 lastMousePos;
    private bool mouseTrackingActive;
    private bool isTempDisabled;

    public override void OnEnter()
    {
        fingerDelta.enabled = true;
        fingerDelta.deltaChanged += OnDeltaChanged;
        targetPosition = player.position;
        mouseTrackingActive = false;
        isTempDisabled = false;
        if (Mouse.current != null)
        {
            lastMousePos = Mouse.current.position.ReadValue();
        }
        directCamera.enabled = true;
        joysticCamera.enabled = false;
    }

    public override void OnLogic()
    {
        if (isTempDisabled || Time.timeScale <= 0f) return;
        if (Mouse.current == null || Camera.main == null) return;
        // Skip mouse steering while interacting with touch so mobile drag stays untouched
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            mouseTrackingActive = false;
            return;
        }

        Vector2 mousePos = Mouse.current.position.ReadValue();
        if (!mouseTrackingActive)
        {
            if ((mousePos - lastMousePos).sqrMagnitude > 4f)
            {
                mouseTrackingActive = true;
            }
            lastMousePos = mousePos;
            if (!mouseTrackingActive) return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        Camera cam = Camera.main;
        Vector3 worldPoint = cam.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, -cam.transform.position.z));
        targetPosition = bounds.ClosestPoint(new Vector2(worldPoint.x, worldPoint.y));
        lastMousePos = mousePos;
    }

    private void OnDeltaChanged(Vector2 screenDelta)
    {
        if (mouseTrackingActive) return;
        Camera cam = Camera.main;
        if (cam == null || Screen.height <= 0) return;
        float currentUnitPerPixel = (cam.orthographicSize * 2f) / Screen.height;

        targetPosition += screenDelta * currentUnitPerPixel;

        targetPosition = bounds.ClosestPoint(targetPosition);
    }

    public override Vector2 DestanationPosition => targetPosition;

    public override void TempDisable(bool disable)
    {
        isTempDisabled = disable;
        if (fingerDelta != null)
        {
            fingerDelta.enabled = !disable;
        }
        mouseTrackingActive = false;
        if (Mouse.current != null)
        {
            lastMousePos = Mouse.current.position.ReadValue();
        }
    }

    public override void OnFixedLogic()
    {
        float dt = Time.fixedDeltaTime;
        Vector2 currentPos = playerRB != null ? playerRB.position : (Vector2)player.position;
        Vector2 delta = targetPosition - currentPos;
        float distanceToTarget = delta.magnitude;

        const float arrivalEpsilon = 0.05f;
        if (distanceToTarget <= arrivalEpsilon || dt <= 0f)
        {
            Input = Vector2.zero;
            if (playerRB != null) playerRB.linearVelocity = Vector2.zero;
            return;
        }

        float magnitude = playerMovement.speedCurve.Evaluate(distanceToTarget);
        float desiredSpeed = Mathf.Max(0f, playerMovement.FinalSpeed * magnitude);
        // Cap velocity so a single physics step can never overshoot targetPosition at high speed.
        float maxSpeedWithoutOvershoot = distanceToTarget / dt;
        float finalSpeed = Mathf.Min(desiredSpeed, maxSpeedWithoutOvershoot);

        Input = delta;
        if (playerRB != null)
        {
            playerRB.linearVelocity = (delta / distanceToTarget) * finalSpeed;
        }
    }


    public override void OnExit()
    {
        if (directCamera != null)
        {
            directCamera.enabled = false;
        }
        if (fingerDelta != null)
        {
            fingerDelta.enabled = false;
            fingerDelta.deltaChanged -= OnDeltaChanged;
        }
    }
}

/// <summary>
/// switches between Joystick and Direct movement states and exposes unified Input/target
/// </summary>
public class MoveSystem : MonoBehaviour
{
    private StateMachine<MoveType, MoveType> sm;
    public Vector2 Input => CurrentState.Input;
    public Vector3 DestanationPosition => CurrentState.DestanationPosition;
    public Vector3 ToDestanation => (Vector2)DestanationPosition - (Vector2)player.position;
    public MoveType CurrentType => sm.ActiveStateName;
    private MoveState CurrentState => (MoveState)sm.ActiveState;

    private void Awake()
    {
        sm = new StateMachine<MoveType, MoveType>(rememberLastState: true);
        sm.AddState(MoveType.Joystick, new JoystickMoveState());
        sm.AddState(MoveType.Direct, new DirectMoveState());

        sm.AddTriggerTransitionFromAny(MoveType.Joystick, MoveType.Joystick);
        sm.AddTriggerTransitionFromAny(MoveType.Direct, MoveType.Direct);

        sm.OnEnter();
    }

    private void OnDestroy()
    {
        sm?.OnExit();
    }

    public void SetActive(bool active)
    {
        enabled = active;
        if (!active && playerRB != null)
        {
            playerRB.linearVelocity = Vector2.zero;
        }
        CurrentState.TempDisable(!active);
    }

    private void Update()
    {
        sm.OnLogic();
    }

    private void FixedUpdate()
    {
        CurrentState.OnFixedLogic();
    }

    [Button]
    public void SwitchTo(MoveType type)
    {
        sm.Trigger(type);
    }

    public static implicit operator Vector2(MoveSystem moveSystem)
    {
        return moveSystem.Input!;
    }
}

public enum MoveType
{
    Joystick,
    Direct
}