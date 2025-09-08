using UnityEngine;
using UnityEngine.UI;

public class HealButtonReader : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Healer _healer;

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
        _healer.Heal();
    }
}
