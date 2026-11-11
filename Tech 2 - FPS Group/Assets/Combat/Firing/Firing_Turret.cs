using UnityEngine;

public class Firing_Turret : FiringObject
{
    [SerializeField] Transform pivot;
    [SerializeField] Transform target;
    [SerializeField] float fireRate = 1;
    [SerializeField] EnemyFollow enemy;

    float firingTimer = 0;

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
        pivot.LookAt(target.position - firingSource.position + pivot.position);

        firingTimer -= Time.deltaTime;

        if (firingTimer <= 0)
        {
            firingTimer += fireRate;
            ObjectFire();
        }
    }
}
