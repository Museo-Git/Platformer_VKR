using UnityEngine;

[RequireComponent(typeof(InputHandler), typeof(Rigidbody2D), typeof(GroundChecker))]
public class PlayerJump : MonoBehaviour
{
    [SerializeField] private float _jumpForce;
    private InputHandler _inputHandler;
    private Rigidbody2D _rigidbody;
    private GroundChecker _groundChecker;
    private SoundsPlayer _holder;

    private void Awake()
    {
        _inputHandler = GetComponent<InputHandler>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _groundChecker = GetComponent<GroundChecker>();
        _holder = GetComponent<SoundsPlayer>();
    }

    private void Update()
    {
        if (_inputHandler.Jump && _groundChecker.IsGrounded)
        {
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpForce);
            _holder.PlayJump();
            _inputHandler.Jump = false;
        }
    }
}
