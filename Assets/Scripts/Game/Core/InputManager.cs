using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public event Action<Vector2> OnLook;

    public event Action<Vector2> OnMove;

    public event Action<float> OnJump;
    public event Action<float> OnJumpEnd;

    public event Action<float> OnSprint;

    public event Action<float> OnAccelerateStart;
    public event Action<float> OnAccelerate;

    public event Action<float> OnBrake;

    public event Action<float> OnDrift;

    public event Action<float> OnReverseStart;
    public event Action<float> OnReverse;

    public event Action<float> OnResetPressed;

    public event Action<float> OnPausePressed;

    [Header("Camera")]
    [SerializeField] private InputActionReference _look;

    [Header("Human")]
    [SerializeField] private InputActionReference _move;
    [SerializeField] private InputActionReference _jump;
    [SerializeField] private InputActionReference _sprint;

    [Header("Car")]
    [SerializeField] private InputActionReference _accelerate;
    [SerializeField] private InputActionReference _brake;
    [SerializeField] private InputActionReference _drift;
    [SerializeField] private InputActionReference _reverse;

    [Header("Gameplay")]
    [SerializeField] private InputActionReference _reset;
    [SerializeField] private InputActionReference _pause;

    private void OnEnable()
    {
        _look.action.Enable();
        _move.action.Enable();
        _jump.action.Enable();
        _sprint.action.Enable();
        _accelerate.action.Enable();
        _brake.action.Enable();
        _drift.action.Enable();
        _reverse.action.Enable();
        _reset.action.Enable();
        _pause.action.Enable();

        _look.action.started += (InputAction.CallbackContext context) => OnLook?.Invoke(context.ReadValue<Vector2>());
        _look.action.performed += (InputAction.CallbackContext context) => OnLook?.Invoke(context.ReadValue<Vector2>());
        _look.action.canceled += (InputAction.CallbackContext context) => OnLook?.Invoke(context.ReadValue<Vector2>());

        _move.action.started += (InputAction.CallbackContext context) => OnMove?.Invoke(context.ReadValue<Vector2>());
        _move.action.performed += (InputAction.CallbackContext context) => OnMove?.Invoke(context.ReadValue<Vector2>());
        _move.action.canceled += (InputAction.CallbackContext context) => OnMove?.Invoke(context.ReadValue<Vector2>());

        _jump.action.started += (InputAction.CallbackContext context) => OnJump?.Invoke(context.ReadValue<float>());
        _jump.action.canceled += (InputAction.CallbackContext context) => OnJumpEnd?.Invoke(context.ReadValue<float>());

        _sprint.action.started += (InputAction.CallbackContext context) => OnSprint?.Invoke(context.ReadValue<float>());
        _sprint.action.canceled += (InputAction.CallbackContext context) => OnSprint?.Invoke(context.ReadValue<float>());

        _accelerate.action.started += (InputAction.CallbackContext context) => OnAccelerateStart?.Invoke(context.ReadValue<float>());
        _accelerate.action.performed += (InputAction.CallbackContext context) => OnAccelerate?.Invoke(context.ReadValue<float>());
        _accelerate.action.canceled += (InputAction.CallbackContext context) => OnAccelerate?.Invoke(context.ReadValue<float>());

        _brake.action.started += (InputAction.CallbackContext context) => OnBrake?.Invoke(context.ReadValue<float>());
        _brake.action.performed += (InputAction.CallbackContext context) => OnBrake?.Invoke(context.ReadValue<float>());
        _brake.action.canceled += (InputAction.CallbackContext context) => OnBrake?.Invoke(context.ReadValue<float>());

        _drift.action.started += (InputAction.CallbackContext context) => OnDrift?.Invoke(context.ReadValue<float>());
        _drift.action.canceled += (InputAction.CallbackContext context) => OnDrift?.Invoke(context.ReadValue<float>());

        _reverse.action.started += (InputAction.CallbackContext context) => OnReverseStart?.Invoke(context.ReadValue<float>());
        _reverse.action.performed += (InputAction.CallbackContext context) => OnReverse?.Invoke(context.ReadValue<float>());
        _reverse.action.canceled += (InputAction.CallbackContext context) => OnReverse?.Invoke(context.ReadValue<float>());

        _reset.action.started += (InputAction.CallbackContext context) => OnResetPressed?.Invoke(context.ReadValue<float>());

        _pause.action.started += (InputAction.CallbackContext context) => OnPausePressed?.Invoke(context.ReadValue<float>());
    }

    private void OnDisable()
    {
        _look.action.started -= (InputAction.CallbackContext context) => OnLook?.Invoke(context.ReadValue<Vector2>());
        _look.action.performed -= (InputAction.CallbackContext context) => OnLook?.Invoke(context.ReadValue<Vector2>());
        _look.action.canceled -= (InputAction.CallbackContext context) => OnLook?.Invoke(context.ReadValue<Vector2>());

        _move.action.started -= (InputAction.CallbackContext context) => OnMove?.Invoke(context.ReadValue<Vector2>());
        _move.action.performed -= (InputAction.CallbackContext context) => OnMove?.Invoke(context.ReadValue<Vector2>());
        _move.action.canceled -= (InputAction.CallbackContext context) => OnMove?.Invoke(context.ReadValue<Vector2>());

        _jump.action.started -= (InputAction.CallbackContext context) => OnJump?.Invoke(context.ReadValue<float>());
        _jump.action.canceled -= (InputAction.CallbackContext context) => OnJumpEnd?.Invoke(context.ReadValue<float>());

        _sprint.action.started -= (InputAction.CallbackContext context) => OnSprint?.Invoke(context.ReadValue<float>());
        _sprint.action.canceled -= (InputAction.CallbackContext context) => OnSprint?.Invoke(context.ReadValue<float>());

        _accelerate.action.started -= (InputAction.CallbackContext context) => OnAccelerateStart?.Invoke(context.ReadValue<float>());
        _accelerate.action.performed -= (InputAction.CallbackContext context) => OnAccelerate?.Invoke(context.ReadValue<float>());
        _accelerate.action.canceled -= (InputAction.CallbackContext context) => OnAccelerate?.Invoke(context.ReadValue<float>());

        _brake.action.started -= (InputAction.CallbackContext context) => OnBrake?.Invoke(context.ReadValue<float>());
        _brake.action.performed -= (InputAction.CallbackContext context) => OnBrake?.Invoke(context.ReadValue<float>());
        _brake.action.canceled -= (InputAction.CallbackContext context) => OnBrake?.Invoke(context.ReadValue<float>());

        _drift.action.started -= (InputAction.CallbackContext context) => OnDrift?.Invoke(context.ReadValue<float>());
        _drift.action.canceled -= (InputAction.CallbackContext context) => OnDrift?.Invoke(context.ReadValue<float>());

        _reverse.action.started -= (InputAction.CallbackContext context) => OnReverseStart?.Invoke(context.ReadValue<float>());
        _reverse.action.performed -= (InputAction.CallbackContext context) => OnReverse?.Invoke(context.ReadValue<float>());
        _reverse.action.canceled -= (InputAction.CallbackContext context) => OnReverse?.Invoke(context.ReadValue<float>());

        _reset.action.started -= (InputAction.CallbackContext context) => OnResetPressed?.Invoke(context.ReadValue<float>());

        _pause.action.started -= (InputAction.CallbackContext context) => OnPausePressed?.Invoke(context.ReadValue<float>());

        _look.action.Disable();
        _move.action.Disable();
        _jump.action.Disable();
        _sprint.action.Disable();
        _accelerate.action.Disable();
        _brake.action.Disable();
        _drift.action.Disable();
        _reverse.action.Disable();
        _reset.action.Disable();
        _pause.action.Disable();
    }
}