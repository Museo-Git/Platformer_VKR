using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DeathScreenController : MonoBehaviour
{
    [SerializeField] private Death _playerDeath;

    [Header("UI Родитель")]
    [SerializeField] private GameObject _deathPanel;

    [Header("UI Элементы")]
    [SerializeField] private Image _background;
    [SerializeField] private RectTransform _titleText;
    [SerializeField] private RectTransform _retryButton;

    [Header("Настройки")]
    [SerializeField] private float duration = 1.0f;

    private void Start()
    {
        _deathPanel.SetActive(false);
    }

    private void OnEnable()
    {
        _playerDeath.IsDead += ShowDeathScreen;
    }

    private void OnDisable()
    {
        _playerDeath.IsDead -= ShowDeathScreen;
    }

    private void ShowDeathScreen()
    {
        _deathPanel.SetActive(true);

        SetAlpha(0);
        _titleText.localScale = Vector3.zero;
        _retryButton.localScale = Vector3.zero;

        StartCoroutine(AnimateScreen());
    }

    private IEnumerator AnimateScreen()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float percent = elapsed / duration;

            SetAlpha(Mathf.Lerp(0, 230f / 255f, percent));

            float scale = Mathf.Lerp(0, 1f, percent);
            _titleText.localScale = new Vector3(scale, scale, 1);
            _retryButton.localScale = new Vector3(scale, scale, 1);

            yield return null;
        }
    }

    private void SetAlpha(float alpha)
    {
        Color color = _background.color;
        color.a = alpha;
        _background.color = color;
    }
}
