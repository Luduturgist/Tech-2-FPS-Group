using NUnit.Framework;
using UnityEngine;

public class DamageOnTrigger : MonoBehaviour
{
    [SerializeField] int damage = 1;
    //[SerializeField] float 

    void OnTriggerEnter(Collider other)
    {
        CombatTarget damageHit;
        if (other.attachedRigidbody != null)
        {
            if (other.attachedRigidbody.TryGetComponent<CombatTarget>(out damageHit))
            {
                damageHit.TakeDamage(damage);
            }
        }
        else if (other.TryGetComponent<CombatTarget>(out damageHit))
        {
            damageHit.TakeDamage(damage);
        }
    }
}
