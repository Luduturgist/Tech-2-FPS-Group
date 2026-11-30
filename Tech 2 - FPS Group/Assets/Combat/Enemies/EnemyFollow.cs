using System;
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
    public Action<CombatTarget> UpdatedTarget;

    protected bool aggro = false;

    private void Start()
    {
        nav = GetComponent<NavMeshAgent>();
        if (target == null || autoTarget)
        {
            target = PlayerMovement.Instance.GetComponent<CombatTarget>();
            UpdatedTarget?.Invoke(target);
        }
    }

    protected virtual void Update()
    {
        TargetAwareness();
    }

    protected void TargetAwareness()
    {
        if (target == null) return;

        float distance = Vector3.Distance(transform.position, target.aimTarget.position);
        //Debug.Log("Distance " + distance + " from " + transform.position + " to " + target.transform.position);

        if (aggro)
        {
            if (nav == null || Vector3.Distance(transform.position, target.transform.position) < nav.stoppingDistance)
            {
                ProcessAttack();
            }

            else
            {
                TrackTarget();
            }
        }
        else if (distance < detectionRange)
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

        if (nav != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, nav.stoppingDistance);
        }
    }

    public virtual void TriggerAggro()
    {
        aggro = true;
        //AlertNearbyEnemies();
        RoomShell.CurrentRoom.contents.LockDoors();
    }

    protected virtual void TrackTarget()
    {
        nav.destination = target.transform.position;
    }

    public virtual void EnemyDeath()
    {
        RoomShell.CurrentRoom.contents.LockDoors(false);
        Destroy(gameObject);
    }

    public void SetTarget(CombatTarget t)
    {
        target = t;
        UpdatedTarget?.Invoke(t);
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
