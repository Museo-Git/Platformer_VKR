using UnityEngine;

[RequireComponent(typeof(Animator), typeof(Rigidbody2D))]
public class EnemyAnimator : MonoBehaviour
{
    private Animator _animator;
    private Rigidbody2D _rigidbody;
    private int _speedHash;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _speedHash = Animator.StringToHash("Speed");
    }

    private void Update()
    {
        _animator.SetFloat(_speedHash, Mathf.Abs(_rigidbody.linearVelocityX));
    }
}