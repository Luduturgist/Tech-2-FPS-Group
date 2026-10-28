using System;
using UnityEngine;

public abstract class ProjectileBehavior : ScriptableObject
{
    [SerializeField] public int fireDamage = 1;
    [SerializeField] public GameObject muzzleFlashParticles;
    [SerializeField] public GameObject impactParticles;

    [NonSerialized] public FiringObject firingObject;

    public void Fire(Transform source, int damage = -int.MaxValue)
    {
        if (damage == -int.MaxValue)
        {
            damage = fireDamage;
        }
        
        ProcessFire(source, damage);
    }

    abstract protected void ProcessFire(Transform source, int damage);
}
