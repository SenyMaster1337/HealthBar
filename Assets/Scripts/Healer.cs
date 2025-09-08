using UnityEngine;

public class Healer : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private int _healValue;

    public void Heal()
    {
        _health.TakeHeal(_healValue);
    }
}
