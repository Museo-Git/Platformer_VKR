using System;
using UnityEngine;

public class Death : MonoBehaviour
{
    [SerializeField] private GameObject _deathParticles;
    private SoundsPlayer _holder;

    public event Action IsDead;


    private void Awake()
    {
        _holder = GetComponent<SoundsPlayer>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.TryGetComponent<Enemy>(out _) || collision.collider.CompareTag("DeathTrigger"))
        {
            Die();
        }
    }

    private void Die()
    {
        if (_deathParticles != null)
        {
            Instantiate(_deathParticles, transform.position, Quaternion.identity);
        }

        Destroy(gameObject, _holder.PlayDeath());
        IsDead?.Invoke();
    }
}
