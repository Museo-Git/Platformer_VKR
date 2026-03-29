using UnityEngine;

[RequireComponent (typeof(Animator), typeof(Rigidbody2D), typeof(GroundChecker))]
public class PlayerAnimator : MonoBehaviour
{
    private Animator _animator;
    private Rigidbody2D _rigidbody;
    private GroundChecker _groundChecker;
    private int _speedHash;
    private int _velocityYHash;
    private int _isGroundedHash;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _groundChecker = GetComponent<GroundChecker>();
        _speedHash = Animator.StringToHash("Speed");
        _velocityYHash = Animator.StringToHash("VelocityY");
        _isGroundedHash = Animator.StringToHash("IsGrounded");
    }

    private void Update()
    {
        _animator.SetFloat(_speedHash, Mathf.Abs(_rigidbody.linearVelocityX));
        _animator.SetFloat(_velocityYHash, _rigidbody.linearVelocityY);
        _animator.SetBool(_isGroundedHash, _groundChecker.IsGrounded);
    }
}
