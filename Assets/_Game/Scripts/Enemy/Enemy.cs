using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private Transform[] _waypoints;
    private Rigidbody2D _rigidbody;
    private int _waypointIndex = 0;
    private float _stopDistance = 0.1f;
    private float _timeOnPoint = 2f;
    private WaitForSeconds _stay;
    private bool _isWaiting;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _stay = new WaitForSeconds(_timeOnPoint);
    }

    private void Update()
    {
        if (_waypoints.Length == 0 || _isWaiting)
        {
            return;
        }

        Patrol();
    }

    private void Patrol()
    {
        Vector2 targetPosition = _waypoints[_waypointIndex].position;
        float distanceX = Mathf.Abs(targetPosition.x - _rigidbody.position.x);

        if (distanceX < _stopDistance)
        {
            StartCoroutine(StayAtPoint());
            return;
        }

        float moveDir = Mathf.Sign(targetPosition.x - _rigidbody.position.x);
        _rigidbody.linearVelocity = new Vector2(moveDir * _speed, _rigidbody.linearVelocity.y);
    }

    private IEnumerator StayAtPoint()
    {
        _isWaiting = true;
        _rigidbody.linearVelocity = Vector2.zero;

        yield return _stay;

        SwitchToNextWaypoint();
    }

    private void SwitchToNextWaypoint()
    {
        _waypointIndex = (_waypointIndex + 1) % _waypoints.Length;
        _isWaiting = false;
    }
}
