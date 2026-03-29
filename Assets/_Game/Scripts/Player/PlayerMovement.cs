using UnityEngine;

[RequireComponent (typeof(InputHandler), typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _speed;
    private InputHandler _inputHandler;
    private Rigidbody2D _rigidbody;
    private float _movement;

    public float Speed => _speed;

    private void Awake()
    {
        _inputHandler = GetComponent<InputHandler>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        _movement = _inputHandler.Horizontal;
    }

    private void FixedUpdate()
    {
        _rigidbody.linearVelocity = new Vector2(_movement * _speed, _rigidbody.linearVelocityY);
    }
}
