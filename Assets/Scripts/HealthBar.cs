using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private Slider _slider;
    [SerializeField] private TMP_Text _healthValue;
    [SerializeField] private float _changeValue;

    private float _delay = 0.05f;
    private Coroutine _coroutine;

    private void Awake()
    {
        _slider.maxValue = _health.Value;
        _slider.value = _health.Value;
        _healthValue.SetText($"{_slider.value}/{_slider.maxValue}");
    }

    private void OnEnable()
    {
        _health.HealthChanged += StartVolumeCount;
    }

    private void OnDisable()
    {
        _health.HealthChanged -= StartVolumeCount;
    }

    private void StartVolumeCount()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);

        _coroutine = StartCoroutine(CountHealthChange());
    }

    private IEnumerator CountHealthChange()
    {
        var wait = new WaitForSeconds(_delay);

        while (_slider.value != _health.Value)
        {
            ChangeHealth();
            yield return wait;
        }
    }

    private void ChangeHealth()
    {
        _slider.value = Mathf.MoveTowards(_slider.value, _health.Value, _changeValue);
        _healthValue.SetText($"{_slider.value}/{_slider.maxValue}");
    }
}
