using Mono.Cecil.Cil;
using System.Diagnostics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class EnemyFollow : MonoBehaviour
{
    [SerializeField] protected float detectionRange = 10;
    [SerializeField] protected NavMeshAgent nav;
    [SerializeField] protected Transform target;
    [SerializeField] protected int attackDamage = 1;

    public UnityEvent SawTarget;

    protected bool aggro = false;

    private void Start()
    {
        nav = GetComponent<NavMeshAgent>();
        if (target == null)
        {
            target = PlayerMovement.Instance.transform;
        }
    }

    protected virtual void Update()
    {
        TargetAwareness();
    }

    protected void TargetAwareness()
    {
        if (target == null) return;

        if(Vector3.Distance(transform.position, target.position) < nav.stoppingDistance)
        {
            ProcessAttack();
        }

        else if (aggro)
        {
            TrackTarget();
        }

        else if (Vector3.Distance(transform.position, target.position) < detectionRange)
        {
            aggro = true;
            SawTarget?.Invoke();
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

    public void TriggerAggro()
    {
        aggro = true;
    }

    void TrackTarget()
    {
        nav.destination = target.position;
    }

    public virtual void DebugDeath()
    {
        Destroy(gameObject);
    }

    public void SetTarget(Transform t)
    {
        target = t;

    }
}
