using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class EnemyFollow : MonoBehaviour
{
    [SerializeField] float detectionRange = 10;
    [SerializeField] NavMeshAgent nav;
    [SerializeField] Transform target;

    public UnityEvent SawTarget;

    bool aggro = false;

    private void Start()
    {
        nav = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (Vector3.Distance(transform.position, target.position) < detectionRange)
        {
            aggro = true;
            SawTarget?.Invoke();
        }

        if (aggro)
        {
            TrackTarget();
        }
    }

    private void OnDrawGizmosSelected()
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
}
