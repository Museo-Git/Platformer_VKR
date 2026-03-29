using System;
using UnityEngine;

public class Collector : MonoBehaviour
{
    private SoundsPlayer _holder;

    public event Action CoinCollected;

    private void Awake()
    {
        _holder = GetComponent<SoundsPlayer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Coin>(out _))
        {
            CoinCollected?.Invoke();
            _holder.PlayPickupCoin();
            Destroy(collision.gameObject);
        }
    }
}
