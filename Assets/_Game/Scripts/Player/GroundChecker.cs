using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    [SerializeField] private float _rayDistance = 1f;
    [SerializeField] private LayerMask _groundLayer;
    private bool _isGrounded;

    public bool IsGrounded => _isGrounded;

    private void Update()
    {
        CheckGround();
    }

    private void CheckGround()
    {
        Debug.DrawRay(transform.position, Vector2.down * _rayDistance, Color.red);

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, _rayDistance, _groundLayer);
        
        _isGrounded = hit.collider != null;
    }
}
