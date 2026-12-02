using UnityEngine;

public class Enemy_Shambler : EnemyFollow
{
    [Header("Shambler")]
    [SerializeField] Transform attackCentre;
    [SerializeField] bool showAttackGizmo = false;
    [SerializeField] float attackingRotationSpeed = 1;

    protected void OnDrawGizmos()
    {
        if (showAttackGizmo)
        {
            Gizmos.color = Color.white;
            Gizmos.matrix = attackCentre.localToWorldMatrix;
            Gizmos.DrawWireCube(Vector3.zero, attackCentre.lossyScale);
        }
    }

    public void AttackAnimationTrigger()
    {
        Collider[] colliders = Physics.OverlapBox(attackCentre.position, attackCentre.lossyScale, attackCentre.rotation);

        foreach (Collider collider in colliders)
        {
            if (CombatTarget.CheckForTarget(collider.gameObject, out CombatTarget target))
            {
                if (target != selfTarget)
                {
                    target.TakeDamage(damage);
                }
            }
        }
    }

    protected override void ProcessAttack()
    {
        animator.SetBool("Attacking", true);
        Vector3 targetPos = target.transform.position;
        targetPos.y = transform.position.y;
        Vector3 targetRot = targetPos - transform.position;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(targetRot.normalized), attackingRotationSpeed * Time.deltaTime);
    }
    protected override void TrackTarget()
    {
        animator.SetBool("Attacking", false);
        nav.SetDestination(target.transform.position);
    }
}
