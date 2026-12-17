using System;
using UnityEngine;

public class CheckCollisionWithFloor : MonoBehaviour
{
    public event Action<bool> OnGroundedUpdated; // true = grounded
    private bool _isGrounded = false;

    private void OnTriggerEnter(Collider other)
    {
        SetGrouneded(true);
    }

    private void OnTriggerStay(Collider other)
    {
        if (!_isGrounded)
            SetGrouneded(true);
    }

    private void OnTriggerExit(Collider other)
    {
        SetGrouneded(false);
    }

    private void SetGrouneded(bool isOn)
    {
        _isGrounded = isOn;
        OnGroundedUpdated?.Invoke(_isGrounded);
    }
}