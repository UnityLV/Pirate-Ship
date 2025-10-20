using System;
using Core.GamePlay.Features.Tools.Scripts;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityHFSM;

public abstract class MoveState : State<MoveType>
{
    public abstract Vector2 Input { get; protected set; }
    public abstract Vector2 DestanationPosition { get; }

    public abstract void TempDisable(bool disable);

    public abstract void OnFixedLogic();
}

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
            //slow down with inertia
            newInput = Vector3.Lerp(Input, Vector3.zero, Time.fixedDeltaTime * 0.7f);
        }
        else
        {
            newInput = joystickInput;
        }

        Input = newInput;

        //move X far from ship on speed increse
        velocity = Mathf.Lerp(velocity, playerRB.linearVelocity.magnitude, 1f * Time.deltaTime);
        if (playerRB.linearVelocity == Vector2.zero)
        {
            velocity = 0;
        }

        if (playerRB.linearVelocity.magnitude < velocity)
        {
            velocity = playerRB.linearVelocity.magnitude;
        }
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
        joystick.enabled = false;
        joystick.Disable();
        joysticCamera.enabled = false;
    }
}

public class DirectMoveState : MoveState
{
    public override Vector2 Input { get; protected set; }
    private Vector2 targetPosition;

    public override void OnEnter()
    {
        fingerDelta.enabled = true;
        fingerDelta.deltaChanged += OnDeltaChanged;
        targetPosition = player.position;
        directCamera.enabled = true;
        joysticCamera.enabled = false;
    }

    private void OnDeltaChanged(Vector2 screenDelta)
    {
        float currentUnitPerPixel = (Camera.main.orthographicSize * 2f) / Screen.height;

        targetPosition += screenDelta * (currentUnitPerPixel) * 1;

        targetPosition = bounds.ClosestPoint(targetPosition);
    }

    public override Vector2 DestanationPosition => targetPosition;

    public override void TempDisable(bool disable)
    {
        fingerDelta.enabled = !disable;
    }

    public override void OnFixedLogic()
    {
        Input = targetPosition - (Vector2)player.position;


        float distanceToTarget = Input.magnitude;
        float magnitude = playerMovement.speedCurve.Evaluate(distanceToTarget);

        var playerMovementFinalSpeed = Input.normalized * (playerMovement.FinalSpeed * magnitude);

        if (distanceToTarget < 0.3f)
        {
            playerRB.linearVelocity = Vector2.zero;
            return;
        }

        playerRB.linearVelocity = playerMovementFinalSpeed;
    }


    public override void OnExit()
    {
        directCamera.enabled = false;
        fingerDelta.enabled = false;
        fingerDelta.deltaChanged -= OnDeltaChanged;
    }
}

public class MoveSystem : MonoBehaviour
{
    private StateMachine<MoveType, MoveType> sm;
    public Vector2 Input => ((MoveState)sm.ActiveState).Input;
    public Vector3 DestanationPosition => ((MoveState)sm.ActiveState).DestanationPosition;
    public Vector3 ToDestanation => (Vector2)DestanationPosition - (Vector2)player.position;
    public MoveType CurrentType => sm.ActiveStateName;

    private void Awake()
    {
        sm = new StateMachine<MoveType, MoveType>(rememberLastState: true);
        sm.AddState(MoveType.Joystick, new JoystickMoveState());
        sm.AddState(MoveType.Direct, new DirectMoveState());

        sm.AddTriggerTransitionFromAny(MoveType.Joystick, MoveType.Joystick);
        sm.AddTriggerTransitionFromAny(MoveType.Direct, MoveType.Direct);

        sm.OnEnter();
    }

    private void OnEnable()
    {
        ((MoveState)sm.ActiveState).TempDisable(false);
    }

    private void OnDisable()
    {
        ((MoveState)sm.ActiveState).TempDisable(true);

    }

    private void Update()
    {
        sm.OnLogic();
    }

    private void FixedUpdate()
    {
        ((MoveState)sm.ActiveState)?.OnFixedLogic();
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