using System;
using UnityEngine;
using UnityEngine.Events;

abstract public class CombatTarget : MonoBehaviour
{
    public UnityEvent<int> DamageEvent;

    public void TakeDamage(int damage)
    {
        ProcessDamage(damage);
        DamageEvent?.Invoke(damage);
    }

    protected abstract void ProcessDamage(int damage);
}
