using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private Coin _coinPrefab;
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private float _spawnDelay = 5f;
    private int _defaultCapacity = 5;
    private int _maxCapacity = 10;
    private Coin[] _activeCoins;
    private ObjectPool<Coin> _pool;
    private WaitForSeconds _wait;

    private void Awake()
    {
        _activeCoins = new Coin[_spawnPoints.Length];
        _pool = new ObjectPool<Coin>(
            createFunc: CreateCoin,
            actionOnGet: OnGetCoin,
            actionOnRelease: OnReleaseCoin,
            actionOnDestroy: OnDestroyCoin,
            collectionCheck: false,
            defaultCapacity: _defaultCapacity,
            maxSize: _maxCapacity
        );
        _wait = new WaitForSeconds(_spawnDelay);
    }

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (enabled)
        {
            yield return _wait;

            TrySpawnCoin();
        }
    }

    private void TrySpawnCoin()
    {
        List<int> freePoints = new List<int>();

        for (int i = 0; i < _spawnPoints.Length; i++)
        {
            if (_activeCoins[i] == null || _activeCoins[i].gameObject.activeSelf == false)
            {
                freePoints.Add(i);
            }
        }

        if (freePoints.Count == 0)
        {
            return;
        }

        int randomIndex = freePoints[Random.Range(0, freePoints.Count)];
        Transform selectedFreePoint = _spawnPoints[randomIndex];

        Coin coin = _pool.Get();
        coin.transform.position = selectedFreePoint.position;
        coin.transform.rotation = Quaternion.identity;

        _activeCoins[randomIndex] = coin;
    }

    private Coin CreateCoin()
    {
        Coin coin = Instantiate(_coinPrefab);
        //coin.IsCollected += HandleCoinCollected;

        return coin;
    }

    private void HandleCoinCollected(Coin coin)
    {
        _pool.Release(coin);
    }

    private void OnGetCoin(Coin coin)
    {
        coin.gameObject.SetActive(true);
    }

    private void OnReleaseCoin(Coin coin)
    {
        coin.gameObject.SetActive(false);
    }

    private void OnDestroyCoin(Coin coin)
    {
        //coin.IsCollected -= HandleCoinCollected;
        Destroy(coin.gameObject);
    }
}
