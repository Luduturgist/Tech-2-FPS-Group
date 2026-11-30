using System;
using UnityEngine;
using UnityEngine.Events;

abstract public class CombatTarget : MonoBehaviour
{
    [Header("Combat Target")]
    public Transform aimTarget;
    public UnityEvent<int> DamageEvent;

    protected virtual void Start()
    {
        if (aimTarget == null)
        {
            aimTarget = transform;
        }
    }

    public void TakeDamage(int damage)
    {
        ProcessDamage(damage);
        DamageEvent?.Invoke(damage);
    }

    protected abstract void ProcessDamage(int damage);
}
