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
    public event Action<float> OnSprintEnd;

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

        _look.action.started += CaptureLook;
        _look.action.performed += CaptureLook;
        _look.action.canceled += CaptureLook;

        _move.action.started += CaptureMove;
        _move.action.performed += CaptureMove;
        _move.action.canceled += CaptureMove;

        _jump.action.started += CaptureJump;
        _jump.action.canceled += CaptureJumpEnd;

        _sprint.action.started += CaptureSprint;
        _sprint.action.canceled += CaptureSprintEnd;

        _accelerate.action.started += CaptureAccelerateStart;
        _accelerate.action.performed += CaptureAccelerate;
        _accelerate.action.canceled += CaptureAccelerate;

        _brake.action.started += CaptureBrake;
        _brake.action.performed += CaptureBrake;
        _brake.action.canceled += CaptureBrake;

        _drift.action.started += CaptureDrift;
        _drift.action.canceled += CaptureDrift;

        _reverse.action.started += CaptureReverseStart;
        _reverse.action.performed += CaptureReverse;
        _reverse.action.canceled += CaptureReverse;

        _reset.action.started += CaptureReset;

        _pause.action.started += CapturePause;
    }

    private void OnDisable()
    {
        _look.action.started -= CaptureLook;
        _look.action.performed -= CaptureLook;
        _look.action.canceled -= CaptureLook;

        _move.action.started -= CaptureMove;
        _move.action.performed -= CaptureMove;
        _move.action.canceled -= CaptureMove;

        _jump.action.started -= CaptureJump;
        _jump.action.canceled -= CaptureJumpEnd;

        _sprint.action.started -= CaptureSprint;
        _sprint.action.canceled -= CaptureSprintEnd;

        _accelerate.action.started -= CaptureAccelerateStart;
        _accelerate.action.performed -= CaptureAccelerate;
        _accelerate.action.canceled -= CaptureAccelerate;

        _brake.action.started -= CaptureBrake;
        _brake.action.performed -= CaptureBrake;
        _brake.action.canceled -= CaptureBrake;

        _drift.action.started -= CaptureDrift;
        _drift.action.canceled -= CaptureDrift;

        _reverse.action.started -= CaptureReverseStart;
        _reverse.action.performed -= CaptureReverse;
        _reverse.action.canceled -= CaptureReverse;

        _reset.action.started -= CaptureReset;

        _pause.action.started -= CapturePause;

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

    private void CaptureLook(InputAction.CallbackContext context) => OnLook?.Invoke(context.ReadValue<Vector2>());

    private void CaptureMove(InputAction.CallbackContext context) => OnMove?.Invoke(context.ReadValue<Vector2>());

    private void CaptureJump(InputAction.CallbackContext context) => OnJump?.Invoke(context.ReadValue<float>());
    private void CaptureJumpEnd(InputAction.CallbackContext context) => OnJumpEnd?.Invoke(context.ReadValue<float>());

    private void CaptureSprint(InputAction.CallbackContext context) => OnSprint?.Invoke(context.ReadValue<float>());
    private void CaptureSprintEnd(InputAction.CallbackContext context) => OnSprintEnd?.Invoke(context.ReadValue<float>());


    private void CaptureAccelerateStart(InputAction.CallbackContext context) => OnAccelerateStart?.Invoke(context.ReadValue<float>());

    private void CaptureAccelerate(InputAction.CallbackContext context) => OnAccelerate?.Invoke(context.ReadValue<float>());


    private void CaptureBrake(InputAction.CallbackContext context) => OnBrake?.Invoke(context.ReadValue<float>());


    private void CaptureDrift(InputAction.CallbackContext context) => OnDrift?.Invoke(context.ReadValue<float>());


    private void CaptureReverseStart(InputAction.CallbackContext context) => OnReverseStart?.Invoke(context.ReadValue<float>());
    private void CaptureReverse(InputAction.CallbackContext context) => OnReverse?.Invoke(context.ReadValue<float>());


    private void CaptureReset(InputAction.CallbackContext context) => OnResetPressed?.Invoke(context.ReadValue<float>());


    private void CapturePause(InputAction.CallbackContext context) => OnPausePressed?.Invoke(context.ReadValue<float>());
}