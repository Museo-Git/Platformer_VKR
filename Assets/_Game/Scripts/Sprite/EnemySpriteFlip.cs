using UnityEngine;

[RequireComponent (typeof(Rigidbody2D))]
public class EnemySpriteFlip : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    private float _invertedX = 1f;
    private float _normalX = -1f;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (_rigidbody.linearVelocityX > 0)
        {
            transform.localScale = new Vector3(_normalX, transform.localScale.y, transform.localScale.z);
        }
        else if (_rigidbody.linearVelocityX < 0)
        {
            transform.localScale = new Vector3(_invertedX, transform.localScale.y, transform.localScale.z);
        }
    }
}
