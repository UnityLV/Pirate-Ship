using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;


//finger control position of X, ship moves towards X
//X exist in a world cords
//Magnidude of direction clampled to 0 - 1
//when drag apply delta to X
public class DirectMovement : MonoBehaviour
{
    public Vector2 _currentDelta;

    public InputAction _inputActions;
    public Vector2 targetPos;

    public Vector2 Input
    {
        get
        {
            Vector2 toX = targetPos - (Vector2)player.position;
            if (toX.magnitude < 0.8f)
            {
                return Vector2.zero;
            }

            return toX.normalized;
        }
    }

    private void Awake()
    {
        // Подписываемся на событие TouchDelta
        _inputActions.performed += OnTouchDeltaPerformed;
        _inputActions.canceled += OnTouchDeltaCanceled;
    }

    private void OnEnable()
    {
        _inputActions.Enable();
    }

    private void OnDisable()
    {
        _inputActions.Disable();
    }

    private void OnTouchDeltaPerformed(InputAction.CallbackContext context)
    {
        _currentDelta = context.ReadValue<Vector2>();
    }

    private void OnTouchDeltaCanceled(InputAction.CallbackContext context)
    {
        // При отмене касания сбрасываем дельту
        _currentDelta = Vector2.zero;
    }

    private void Update()
    {
        float currentUnitPerPixel = (Camera.main.orthographicSize * 2f) / Screen.height;

        targetPos += _currentDelta * (currentUnitPerPixel);
    }
}