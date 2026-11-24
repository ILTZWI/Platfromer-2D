using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float HealthLevel { get; private set; } = 100;
    public float HealthLevelMax { get; private set; } = 100;
    public float HealthLevelMin { get; private set; } = 0;

    public event Action HealthChanged;

    public void TakeDamage(float damage)
    {
        HealthLevel -= damage;
        HealthChanged?.Invoke();
    }

    public void Healthing(float healingValue)
    {
        Debug.Log("хил 2    ");
        HealthLevel += healingValue;
        HealthChanged?.Invoke();

    }
}
