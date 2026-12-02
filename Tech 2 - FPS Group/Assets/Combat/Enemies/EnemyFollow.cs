using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class EnemyFollow : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] public float detectionRange = 10;
    [NonSerialized] public CombatTarget target;
    [SerializeField] protected int attackDamage = 1;
    [NonSerialized] public Animator animator;
    [SerializeField] bool autoTarget = false;
    [SerializeField] float confusedTime = 2;
    [SerializeField] public int damage = 1;
    //[SerializeField] SteamDetector detection;

    public UnityEvent SawTarget;
    public Action<CombatTarget> UpdatedTarget;
    Vector3 spawnPos;
    public NavMeshAgent nav;
    protected CombatTarget selfTarget;

    protected bool aggro = false;

    private void Start()
    {
        nav = GetComponent<NavMeshAgent>();
        selfTarget = GetComponent<CombatTarget>();
        if (nav != null)
        {
            NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 10, NavMesh.AllAreas);
            nav.Warp(hit.position);
            nav.enabled = true;
        }
        animator = GetComponent<Animator>();
        target = GetComponent<CombatTarget>();
        if (target == null || autoTarget)
        {
            target = PlayerMovement.Instance.GetComponent<CombatTarget>();
        }
        UpdatedTarget?.Invoke(target);
        spawnPos = transform.position;
        //detection.Detected += FindSteamContainer;
    }

    protected virtual void Update()
    {
        TargetAwareness();
    }

    // public void FindSteamContainer(SteamContainer steam)
    // {
    //     if (steam.TryGetComponent<CombatTarget>(out CombatTarget t))
    //     {
    //         float targetDistance = Vector3.Distance(transform.position, target.transform.position);
    //         float newDistance = Vector3.Distance(transform.position, t.transform.position);

    //         if (targetDistance > newDistance)
    //         {
    //             this.target = t;
    //             UpdatedTarget?.Invoke(t);
    //         }

    //     }
    // }

    public void AnimationPlayerDamage()
    {
        PlayerMovement.Instance.GetComponent<CombatTarget>().TakeDamage(damage);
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

            else if (distance < detectionRange)
            {
                TrackTarget();
            }
            else
            {
                StartCoroutine(StopFollowingPlayer());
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

    IEnumerator StopFollowingPlayer()
    {
        aggro = false;
        yield return new WaitForSeconds(confusedTime);
    }

    public virtual void TriggerAggro()
    {
        aggro = true;
        //AlertNearbyEnemies();
        if (RoomShell.CurrentRoom != null)
        {
            RoomShell.CurrentRoom.contents.LockDoors();
        }
    }

    protected virtual void TrackTarget()
    {
        nav.destination = target.transform.position;
    }

    public virtual void EnemyDeath()
    {
        if (RoomShell.CurrentRoom != null)
        {
            RoomShell.CurrentRoom.contents.LockDoors(false);
        }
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
