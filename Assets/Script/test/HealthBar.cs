using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Slider easeHealthSlider;

    [SerializeField] private float lerpSpeed = 8f;

    private float _currentHealth;
    private float _maxHealth = 100f;

    private void Awake()
    {
        SetHealth(_maxHealth, _maxHealth, true);
    }

    private void Update()
    {
        if (easeHealthSlider == null)
            return;

        easeHealthSlider.value = Mathf.Lerp(
            easeHealthSlider.value,
            _currentHealth,
            lerpSpeed * Time.deltaTime
        );
    }

    public void SetHealth(float currentHealth, float maxHealth, bool instant = false)
    {
        _maxHealth = Mathf.Max(1f, maxHealth);
        _currentHealth = Mathf.Clamp(currentHealth, 0f, _maxHealth);

        if (healthSlider != null)
        {
            healthSlider.maxValue = _maxHealth;
            healthSlider.value = _currentHealth;
        }

        if (easeHealthSlider != null)
        {
            easeHealthSlider.maxValue = _maxHealth;

            if (instant)
                easeHealthSlider.value = _currentHealth;
        }
    }
}