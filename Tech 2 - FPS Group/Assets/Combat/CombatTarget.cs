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

    public static bool CheckForTarget(GameObject other, out CombatTarget hit)
    {
        hit = null;
        if (other == null)
        {
            return false;
        }


        CombatTarget target;

        if (!other.TryGetComponent<CombatTarget>(out target))
        {
            if (!other.TryGetComponent<Collider>(out Collider collider) || collider.attachedRigidbody == null || !collider.attachedRigidbody.TryGetComponent<CombatTarget>(out target))
            {
                return false;
            }
        }

        hit = target;
        return true;
    }
}
