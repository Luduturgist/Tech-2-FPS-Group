using System;
using UnityEngine;
using UnityEngine.Events;

abstract public class CombatTarget : MonoBehaviour
{
    public UnityEvent<int> DamageEvent;
    public Action<int> DamageAction;

    public void TakeDamage(int damage)
    {
        ProcessDamage(damage);
        DamageAction?.Invoke(damage);
        DamageEvent?.Invoke(damage);
    }

    protected abstract void ProcessDamage(int damage);
}
