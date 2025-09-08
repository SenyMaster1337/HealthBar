using UnityEngine;
using UnityEngine.UI;

public class DamageButtonReader : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Damager _damager;

    private void OnEnable()
    {
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        _damager.Attack();
    }
}
