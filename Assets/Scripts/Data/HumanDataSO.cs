using UnityEngine;

[CreateAssetMenu(fileName = "HumanData", menuName = "Human/HumanData")]

public class HumanDataSO : ScriptableObject
{
    // SETTERS
    [SerializeField] private int _life;
    [SerializeField] private float _walkSpeed;
    [SerializeField] private float _sprintSpeed;
    [SerializeField] private float _jumpForce;

    [Header("Jump Feel")]
    [SerializeField] private float _risingMultiplier = 1.6f;
    [SerializeField] private float _fallMultiplier = 2.5f;
    [SerializeField] private float _lowJumpMultiplier = 3f;

    // GETTERS
    public int Life => _life;
    public float WalkSpeed => _walkSpeed;
    public float SprintSpeed => _sprintSpeed;
    public float JumpForce => _jumpForce;
    public float RisingMultiplier => _risingMultiplier;
    public float FallMultiplier => _fallMultiplier;
    public float LowJumpMultiplier => _lowJumpMultiplier;
}