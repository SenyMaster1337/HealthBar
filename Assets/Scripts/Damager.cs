using UnityEngine;

public class Damager : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private int _damage;

    public void Attack()
    {
        _health.TakeDamage(_damage);
    }
}
