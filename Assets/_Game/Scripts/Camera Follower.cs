using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _smoothTime = 0.25f;
    private Vector3 velocity = Vector3.zero;

    [Header("Смещение")]
    public Vector2 offset = new Vector2(0f, 2f);

    private void LateUpdate()
    {
        if (_target == null)
        {
            return;
        }

        Vector3 targetPosition = new Vector3(_target.position.x + offset.x, _target.position.y + offset.y, transform.position.z);

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, _smoothTime);
    }
}