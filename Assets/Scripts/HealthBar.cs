using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] protected Health _health;
    [SerializeField] protected HealthSlider _healthSlider;
    [SerializeField] protected HealthText _healthTextValue;

    private void OnEnable()
    {
        _health.HealthChanged += ChangeHealth;
    }

    private void OnDisable()
    {
        _health.HealthChanged -= ChangeHealth;
    }

    private void Start()
    {
        _healthSlider.ChangeValue(_health.CurrentValue);
        _healthTextValue.ChangeText(_health.CurrentValue, _health.MaxValue);
    }

    public virtual void ChangeHealth()
    {
        _healthSlider.ChangeValue(_health.CurrentValue / _health.MaxValue);
        _healthTextValue.ChangeText(_health.CurrentValue, _health.MaxValue);
    }
}
