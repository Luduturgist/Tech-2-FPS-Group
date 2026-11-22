using UnityEngine;

public class Firing_Turret : FiringObject
{
    [SerializeField] Transform pivot;
    [SerializeField] CombatTarget target;
    [SerializeField] float fireRate = 1;
    [SerializeField] EnemyFollow enemy;

    float firingTimer = 0;

    public bool active = false;


    protected override void Start()
    {
        base.Start();

        if (pivot == null)
        {
            pivot = transform;
        }

        if (target == null && enemy != null)
        {
            target = enemy.target;
        }
    }

    void Update()
    {
        if (active)
        {
            ProcessFire(Time.deltaTime);
        }
    }

    void ProcessFire(float delta)
    {
        pivot.LookAt(target.aimTarget.position - firingSource.position + pivot.position);

        firingTimer -= delta;

        if (firingTimer <= 0)
        {
            firingTimer += fireRate;
            ObjectFire();
        }
    }

    public void ToggleActive(bool active)
    {
        active = this.active;
    }
}
