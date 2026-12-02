using System;
using UnityEditor;
using UnityEngine;
using static Unity.VisualScripting.Member;

public abstract class ProjectileBehavior : ScriptableObject
{
    [SerializeField] public int fireDamage = 1;
    [SerializeField] public GameObject muzzleFlashParticles;
    [SerializeField] public GameObject impactParticles;
    //public GameObject weapon;

    [NonSerialized] public FiringObject firingObject;

    public virtual void Ready() { }

    public virtual void Dismantle() { }

    public void Fire(Transform source, int damage = -int.MaxValue)
    {
        if (damage == -int.MaxValue)
        {
            damage = fireDamage;
        }
        
        ProcessFire(source, damage);
    }

    abstract protected void ProcessFire(Transform source, int damage);

    protected Quaternion ReflectImpact(Vector3 surfaceNormal, Vector3 sourceDir = default)
    {
        Vector3 reflectDir = Vector3.Reflect(sourceDir, surfaceNormal);

        return Quaternion.LookRotation(reflectDir, surfaceNormal);
    }
}
