using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;


//finger control position of X, ship moves towards X
//X exist in a world cords
//Magnidude of direction clampled to 0 - 1
//when drag apply delta to X
public class FingerDelta : MonoBehaviour
{
    public InputAction _inputActions;
    public event Action<Vector2> deltaChanged;

    private void Awake()
    {
        _inputActions.performed += OnTouchDeltaPerformed;
        _inputActions.canceled += OnTouchDeltaCanceled;
    }

    private void OnDestroy()
    {
        _inputActions.performed -= OnTouchDeltaPerformed;
        _inputActions.canceled -= OnTouchDeltaCanceled;
        _inputActions.Dispose();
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
        deltaChanged?.Invoke(context.ReadValue<Vector2>());
    }

    private void OnTouchDeltaCanceled(InputAction.CallbackContext context)
    {
        deltaChanged?.Invoke(Vector2.zero);
    }
}