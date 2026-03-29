using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChangeInfo : MonoBehaviour
{
    [SerializeField] private Collector _playerCollector;
    [SerializeField] private TextMeshProUGUI _textMeshPro;
    [SerializeField] private Image _victoryScreen;
    [SerializeField] private int _neededCoins;

    private int _currentCoins;

    private void Awake()
    {
        _currentCoins = 0;
        _victoryScreen.enabled = false;
        _textMeshPro.text = $"{_currentCoins}/{_neededCoins}";
    }

    private void OnEnable()
    {
       _playerCollector.CoinCollected += UpdateInfo;
    }

    private void OnDisable()
    {
        _playerCollector.CoinCollected -= UpdateInfo;
    }

    private void UpdateInfo()
    {
        _currentCoins++;

        _textMeshPro.text = $"{_currentCoins}/{_neededCoins}";

        if (_currentCoins >= _neededCoins)
        {
            _victoryScreen.enabled = true;
            Time.timeScale = 0f;
            StartCoroutine(BackToMenu());
        }
    }

    private IEnumerator BackToMenu()
    {
        yield return new WaitForSecondsRealtime(8f);

        Time.timeScale = 1f;
        LoadLevel.LoadMainMenu();
    }
}
