using UnityEngine;

public class Firing_Turret : FiringObject
{
    [SerializeField] Transform pivot;
    [SerializeField] CombatTarget target;
    [SerializeField] float fireRate = 1;
    [SerializeField] EnemyFollow enemy;
    [SerializeField] float range = 10;
    [SerializeField] float rotationSpeed = 10;

    float firingTimer = 0;

    public bool active = false;
    bool InRange => target != null && Vector3.Distance(target.aimTarget.position, transform.position) <= range;


    protected override void Start()
    {
        base.Start();

        if (pivot == null)
        {
            pivot = transform;
        }

        if (enemy != null)
        {
            enemy.UpdatedTarget += UpdateTarget;
            range = enemy.detectionRange;
        }

        if (target == null)
        {
            if (enemy != null)
            {
                target = enemy.target;
            }
            else
            {
                target = PlayerMovement.Instance.GetComponent<CombatTarget>();
            }
        }
    }

    void Update()
    {
        if (active)
        {
            ProcessFire(Time.deltaTime);
        }
    }

    void UpdateTarget(CombatTarget t)
    {
        target = t;
    }

    void ProcessFire(float delta)
    {
        if (firingTimer > 0)
        {
            firingTimer -= delta;
        }

        if (target == null || !InRange) return;

        Quaternion newRot = Quaternion.Slerp(pivot.rotation, Quaternion.LookRotation(target.transform.position - pivot.transform.position), Time.deltaTime * rotationSpeed);
        pivot.rotation = newRot;

        if (firingTimer <= 0)
        {
            if (InRange)
            {
                firingTimer += fireRate;
                ObjectFire();
            }
            else
            {
                firingTimer = 0;
            }
        }
    }

    public void ToggleActive(bool active)
    {
        active = this.active;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
