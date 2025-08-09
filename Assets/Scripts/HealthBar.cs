using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health targetHealth;
    [SerializeField] private Slider slider;
    [SerializeField] private Image fillImage;

    private void Start()
    {
        if (targetHealth == null) Debug.LogError("HealthBar: targetHealth not set.");
        if (slider == null && fillImage == null) Debug.LogError("HealthBar: slider or fillImage must be set.");

        if (targetHealth != null)
        {
            targetHealth.OnHealthChanged += UpdateBar;
            UpdateBar(targetHealth.currentHealth, targetHealth.maxHealth);
        }
    }

    private void OnDestroy()
    {
        if (targetHealth != null) targetHealth.OnHealthChanged -= UpdateBar;
    }

    private void UpdateBar(int current, int max)
    {
        float t = max == 0 ? 0f : (float)current / (float)max;
        if (slider != null) slider.value = t;
        if (fillImage != null) fillImage.fillAmount = t;
    }
}
