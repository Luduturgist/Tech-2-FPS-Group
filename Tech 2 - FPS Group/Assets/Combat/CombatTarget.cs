using System;
using UnityEngine;
using UnityEngine.Events;

abstract public class CombatTarget : MonoBehaviour
{
    [Header("Combat Target")]
    public UnityEvent<int> DamageEvent;
    public Transform aimTarget { get; private set; }

    private void Start()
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
