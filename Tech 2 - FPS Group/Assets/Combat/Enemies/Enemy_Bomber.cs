using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Bomber : EnemyFollow
{
    [SerializeField] float explosionDelay = 1.5f;
    [SerializeField] float explosionRadius = 3;
    [SerializeField] LayerMask explosionMask;
    [SerializeField] ParticleSystem explosionVFX;

    float timer = -1;

    protected override void ProcessAttack()
    {
        if (timer >= 0)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                Debug.Log("boom");
                List<CombatTarget> targets = GetRigidbodiesInRadius();
                if (targets.Count > 0)
                {
                    //Debug.Log("some");
                    foreach(CombatTarget tar in targets)
                    {
                        tar.TakeDamage(attackDamage);
                    }
                    explosionVFX.transform.parent = transform.parent;
                    explosionVFX.Play();
                    Destroy(gameObject);
                }
            }
        }
        else if (timer == -1)
        {
            timer = explosionDelay;
            target = transform;
        }
    }

    void Explode()
    {
        Debug.Log("boom");
        List<CombatTarget> targets = GetRigidbodiesInRadius();
        if (targets.Count > 0)
        {
            //Debug.Log("some");
            foreach(CombatTarget tar in targets)
            {
                tar.TakeDamage(attackDamage);
            }
            explosionVFX.transform.parent = transform.parent;
            explosionVFX.Play();
            Destroy(gameObject);
        }
    }

    // IEnumerator DelayDestroy(ParticleSystem part)
    // {
    //     yield return new WaitWhile(() => part.IsAlive());
    //     Destroy(gameObject);
    // }

    public List<CombatTarget> GetRigidbodiesInRadius()
    {
        // 1. Gather all colliders in the area
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius, explosionMask);
        
        // 2. Use a HashSet to avoid duplicates if an object has multiple colliders
        List<CombatTarget> combatTargets = new List<CombatTarget>();

        foreach (Collider col in colliders)
        {
            CombatTarget ct;
            // 3. Check if the collider is attached to a Rigidbody
            if (col.attachedRigidbody != null && col.attachedRigidbody.TryGetComponent<CombatTarget>(out ct))
            {
                combatTargets.Add(ct);
                Debug.Log("found");
            }
        }

        // Convert back to a list to use it elsewhere
        return combatTargets;
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }

    override public void DebugDeath()
    {
        
    }


}
