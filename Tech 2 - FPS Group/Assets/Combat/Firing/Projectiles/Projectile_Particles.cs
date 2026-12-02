using UnityEngine;

public class Projectile_Particles : ProjectileBehavior
{
    ImpactParticles impacts;

    public override void Ready()
    {
        firingObject.weaponObj.GetComponentInChildren<ImpactParticles>();
        impacts.Impacted += ProcessDamage;
    }

    protected override void ProcessFire(Transform source, int damage)
    {
        
    }

    void ProcessDamage(CombatTarget target)
    {

    }
}
