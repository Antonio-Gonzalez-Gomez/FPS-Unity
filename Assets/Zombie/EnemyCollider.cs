using System;
using UnityEngine;

public class EnemyCollider : MonoBehaviour
{
    [SerializeField] float damageMultiplier;
    public event Action<float> DamageEvent;

    public void TakeDamage(float damage)
    {
        DamageEvent?.Invoke(damage * damageMultiplier);
    }
}
