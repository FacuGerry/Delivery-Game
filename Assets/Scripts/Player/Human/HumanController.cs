using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

[RequireComponent(typeof(Rigidbody))]
public class HumanController : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private HumanDataSO _data;
    [SerializeField] private float _rotationSpeed = 15f;

    [Header("References")]
    [SerializeField] private CheckCollisionWithFloor _checkColl;

    private Rigidbody _rb;

    private Vector2 _walkInput;
    private bool _wantsSprint;
    private bool _wantsJump;
    private bool _jumpHeld = false;
    private bool _canJump = false;

    private InputManager _inputMng;

    private Vector3 _movingDirection;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        if (ServiceProvider.Instance)
        {
            _inputMng = ServiceProvider.Instance.InputManager;
            CaptureInput(true);
        }
    }

    private void OnEnable()
    {
        _checkColl.OnGroundedUpdated += UpdateJump;
    }

    private void FixedUpdate()
    {
        CheckRotation();
        MovePlayer();
        Jump();
        CalculateJumpMultiplier();
    }

    private void OnDisable()
    {
        CaptureInput(false);
        _checkColl.OnGroundedUpdated -= UpdateJump;
    }

    // CAPTURE INPUT --------------------

    private void CaptureInput(bool isEnabling)
    {
        if (!_inputMng)
            return;

        if (isEnabling)
        {
            _inputMng.OnMove += CaptureWalk;
            _inputMng.OnJump += CaptureJump;
            _inputMng.OnJumpEnd += CaptureJumpCanceled;
            _inputMng.OnSprint += CaptureSprint;
            _inputMng.OnSprintEnd += CaptureSprintCanceled;

            return;
        }

        _inputMng.OnMove -= CaptureWalk;
        _inputMng.OnJump -= CaptureJump;
        _inputMng.OnJumpEnd -= CaptureJumpCanceled;
        _inputMng.OnSprint -= CaptureSprint;
        _inputMng.OnSprintEnd -= CaptureSprintCanceled;
    }

    private void CaptureWalk(Vector2 movement)
    {
        _walkInput = movement;
    }

    private void CaptureJump(float jump)
    {
        _wantsJump = true;
        _jumpHeld = true;
    }

    private void CaptureJumpCanceled(float jump)
    {
        _wantsJump = false;
        _jumpHeld = false;
    }

    private void CaptureSprint(float sprint) => _wantsSprint = true;

    private void CaptureSprintCanceled(float sprint) => _wantsSprint = false;

    // MOVEMENT --------------------
    private void MovePlayer()
    {
        if (_walkInput.sqrMagnitude < 0.01f)
        {
            _rb.linearVelocity = new Vector3(0f, _rb.linearVelocity.y, 0f);
            return;
        }

        float speed = _wantsSprint ? _data.SprintSpeed : _data.WalkSpeed;
        Vector3 targetVelocity = _movingDirection * speed;
        _rb.linearVelocity = new Vector3(targetVelocity.x, _rb.linearVelocity.y, targetVelocity.z);
    }

    // ROTATION --------------------
    private void CheckRotation()
    {
        Vector3 fwd = Camera.main.transform.forward;
        fwd.y = 0f;
        fwd.Normalize();

        Vector3 right = Camera.main.transform.right;
        right.y = 0f;
        right.Normalize();

        _movingDirection = (fwd * _walkInput.y + right * _walkInput.x).normalized;

        if (_movingDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(_movingDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.fixedDeltaTime);
        }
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
