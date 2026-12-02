using UnityEngine;

[CreateAssetMenu(fileName = "Particle Projectile", menuName = "Firing Behaviors/Particle Projectile")]
public class Projectile_Particles : ProjectileBehavior
{
    [SerializeField] GameObject weaponParticles;
    CombatParticles impacts;
    int dmg;

    public override void Ready()
    {
        impacts = Instantiate(weaponParticles, firingObject.muzzlePos).GetComponent<CombatParticles>();
        impacts.Impacted += ProcessDamage;
    }

    public override void Dismantle()
    {
        impacts.Impacted -= ProcessDamage;
        Destroy(impacts.gameObject);
    }

    protected override void ProcessFire(Transform source, int damage)
    {
        dmg = damage;
        impacts.particles.Play();
    }

    void ProcessDamage(CombatTarget target, Vector3 hitPos, Vector3 hitNormal, Vector3 particleDir)
    {
        target.TakeDamage(dmg);
        Quaternion reflection = ReflectImpact(hitNormal, particleDir);
        firingObject.ShowImpact(hitPos, reflection);
    }
}
