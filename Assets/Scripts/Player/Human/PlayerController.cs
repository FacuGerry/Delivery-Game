using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference _walk;
    [SerializeField] private InputActionReference _jump;
    [SerializeField] private InputActionReference _sprint;

    [Header("Data")]
    [SerializeField] private HumanDataSO _data;

    [Header("References")]
    [SerializeField] private CheckCollisionWithFloor _checkColl;

    private Rigidbody _rb;

    private Vector2 _walkInput;
    private bool _wantsSprint;
    private bool _wantsJump;
    public bool _jumpHeld = false;
    private bool _canJump = false;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        MovePlayer();
        Jump();
        CalculateJumpMultiplier();
    }

    private void OnEnable()
    {
        _walk.action.Enable();
        _walk.action.started += CaptureWalk;
        _walk.action.performed += CaptureWalk;
        _walk.action.canceled += CaptureWalk;

        _jump.action.Enable();
        _jump.action.started += CaptureJump;
        _jump.action.canceled += CaptureJumpCanceled;

        _sprint.action.Enable();
        _sprint.action.started += CaptureSprint;
        _sprint.action.canceled += CaptureSprintCanceled;

        _checkColl.OnGroundedUpdated += UpdateJump;
    }


    private void OnDisable()
    {
        _walk.action.started -= CaptureWalk;
        _walk.action.performed -= CaptureWalk;
        _walk.action.canceled -= CaptureWalk;
        _walk.action.Disable();

        _jump.action.started -= CaptureJump;
        _jump.action.canceled -= CaptureJumpCanceled;
        _jump.action.Disable();

        _sprint.action.started -= CaptureSprint;
        _sprint.action.canceled -= CaptureSprintCanceled;
        _sprint.action.Disable();

        _checkColl.OnGroundedUpdated -= UpdateJump;
    }

    // CAPTURE INPUT --------------------
    private void CaptureWalk(InputAction.CallbackContext context) => _walkInput = context.ReadValue<Vector2>();

    private void CaptureJump(InputAction.CallbackContext context)
    {
        _wantsJump = true;
        _jumpHeld = true;
    }

    private void CaptureJumpCanceled(InputAction.CallbackContext context)
    {
        _wantsJump = false;
        _jumpHeld = true;
    }

    private void CaptureSprint(InputAction.CallbackContext context) => _wantsSprint = true;

    private void CaptureSprintCanceled(InputAction.CallbackContext context) => _wantsSprint = false;

    // MOVEMENT --------------------
    private Vector3 CalculateDirection()
    {
        Vector3 direction = (transform.forward * _walkInput.y + transform.right * _walkInput.x).normalized;
        return direction;
    }

    private void MovePlayer()
    {
        float speed = _wantsSprint ? _data.SprintSpeed : _data.WalkSpeed;
        _rb.AddForce(CalculateDirection() * speed, ForceMode.Force);
    }

    // JUMP --------------------
    private void UpdateJump(bool isOnGroud) => _canJump = isOnGroud;

    private void Jump()
    {
        if (_canJump && _wantsJump)
            _rb.AddForce(Vector3.up * _data.JumpForce, ForceMode.Impulse);
    }

    private void CalculateJumpMultiplier()
    {
        if (_rb.linearVelocity.y < 0)
        {
            _rb.linearVelocity += Vector3.up * (Physics.gravity.y * (_data.FallMultiplier - 1) * Time.fixedDeltaTime);
        }
        else if (_rb.linearVelocity.y > 0)
        {
            float multiplier = _jumpHeld ? _data.RisingMultiplier : _data.LowJumpMultiplier;
            _rb.linearVelocity += Vector3.up * (Physics.gravity.y * (multiplier - 1) * Time.fixedDeltaTime);
        }
    }
}
