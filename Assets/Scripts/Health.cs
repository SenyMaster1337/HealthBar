using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float _value;

    public event Action HealthChanged;

    public float Value => _value;

    public void TakeDamage(int damage)
    {
        _value -= damage;
        HealthChanged?.Invoke();
    }

    public void TakeHeal(int heal)
    {
        _value += heal;
        HealthChanged?.Invoke();
    }
}
