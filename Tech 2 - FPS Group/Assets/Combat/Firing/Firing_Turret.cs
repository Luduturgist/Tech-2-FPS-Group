using UnityEngine;

public class Firing_Turret : FiringObject
{
    [SerializeField] Transform target;
    [SerializeField] float fireRate = 1;

    float firingTimer = 0;

    void Update()
    {
        transform.LookAt(target.position - firingSource.position + transform.position);

        firingTimer -= Time.deltaTime;

        if (firingTimer <= 0)
        {
            firingTimer += fireRate;
            ObjectFire();
        }
    }
}
