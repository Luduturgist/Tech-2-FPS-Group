using System;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "Blank_Cast", menuName = "Firing Behaviors/Fire Cast")]
public class Projectile_Cast : ProjectileBehavior
{
    [SerializeField] float max_distance = 50;
    [SerializeField] LayerMask mask;

    private void Reset()
    {
        mask = LayerMask.GetMask("Combat", "Terrain");
    }

    override protected void ProcessFire(Transform source, int damage)
    {
        if (source == null) return;

        RaycastHit hit;

        if (!Physics.Raycast(source.position, source.forward, out hit, max_distance, mask)) return;

        CombatTarget damageHit;
        if (hit.rigidbody != null)
        {
            if (hit.rigidbody.TryGetComponent<CombatTarget>(out damageHit))
            {
                damageHit.TakeDamage(damage);
            }
        }
        else if (hit.collider.TryGetComponent<CombatTarget>(out damageHit))
        {
            damageHit.TakeDamage(damage);
        }

        //Vector3 reflectDir = Vector3.Reflect(source.forward, hit.normal);

        //Quaternion rot = Quaternion.LookRotation(reflectDir, hit.normal);

        // Quaternion rot = Quaternion.FromToRotation(hit.collider.transform.up, Vector3.Reflect(source.forward, hit.normal));
        // //Vector3 newRot = ;

        Quaternion reflected = ReflectImpact(hit.normal, source.forward);

        firingObject.ShowImpact(hit.point, reflected);
        //Debug.Log(hit.normal);
    }
}
