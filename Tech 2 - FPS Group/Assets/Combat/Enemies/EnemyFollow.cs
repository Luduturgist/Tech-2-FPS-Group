using System.Collections.Generic;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class EnemyFollow : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] protected float detectionRange = 10;
    [SerializeField] protected NavMeshAgent nav;
    [SerializeField] public CombatTarget target;
    [SerializeField] protected int attackDamage = 1;
    [SerializeField] public Animator animator;
    [SerializeField] bool autoTarget = false;

    public UnityEvent SawTarget;

    protected bool aggro = false;

    private void Start()
    {
        nav = GetComponent<NavMeshAgent>();
        if (target == null || autoTarget)
        {
            target = PlayerMovement.Instance.GetComponent<CombatTarget>();
        }
    }

    protected virtual void Update()
    {
        TargetAwareness();
    }

    protected void TargetAwareness()
    {
        if (target == null) return;

        if (aggro)
        {
            if (Vector3.Distance(transform.position, target.transform.position) < nav.stoppingDistance)
            {
                ProcessAttack();
            }

            else
            {
                TrackTarget();
            }
        }
        else if (Vector3.Distance(transform.position, target.transform.position) < detectionRange)
        {
            TriggerAggro();
            SawTarget?.Invoke();
            animator.SetBool("Chasing", true);
        }
    }

    protected virtual void ProcessAttack() {}

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.coral;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, nav.stoppingDistance);
    }

    public virtual void TriggerAggro()
    {
        aggro = true;
        //AlertNearbyEnemies();
    }

    void TrackTarget()
    {
        nav.destination = target.transform.position;
    }

    public virtual void EnemyDeath()
    {
        Destroy(gameObject);
    }

    public void SetTarget(CombatTarget t)
    {
        target = t;
    }

    protected void AlertNearbyEnemies()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRange);

        foreach (Collider hit in hits)
        {
            EnemyFollow enemy;
            if (!hit.TryGetComponent<EnemyFollow>(out enemy))
            {
                if (hit.attachedRigidbody == null || !hit.attachedRigidbody.TryGetComponent<EnemyFollow>(out enemy))
                {
                    continue;
                }
            }
            
            if (!enemy.aggro)
            {
                enemy.TriggerAggro();
                print("alluy");
            }
        }
    }
}
