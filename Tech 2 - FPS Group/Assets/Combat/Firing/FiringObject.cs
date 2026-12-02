using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class FiringObject : MonoBehaviour
{
    public ProjectileBehavior projectile;
    [SerializeField] public Transform firingSource;
    [SerializeField] public Transform muzzlePos;
    [SerializeField] GameObject weapon;

    ParticleSystem muzzleFlash;
    GameObject impactPrefab;
    List<PooledParticle> impactPool;
    [NonSerialized] public GameObject weaponObj;

    protected virtual void Start()
    {
        impactPool = new List<PooledParticle>();

        if (projectile != null)
        {
            SwitchProjectile(projectile, true);
        }

        if (firingSource == null)
        {
            firingSource = transform;
        }

        if (muzzlePos == null)
        {
            muzzlePos = firingSource;
        }
    }

    public void ObjectFire(int damage = -int.MaxValue)
    {
        if (projectile == null)
        {
            Debug.LogWarning("Empty Particle");
            return;
        }

        if (damage == -int.MaxValue)
        {
            projectile.Fire(firingSource);
        }
        else
        {
            projectile.Fire(firingSource, damage);
        }
        //print("pdew");

        muzzleFlash.Play();
    }

    public void SwitchProjectile(ProjectileBehavior newProjectile, bool init = false)
    {
        if (projectile != null && !init)
        {
            projectile.Dismantle();
            Destroy(projectile);
        }

        projectile = Instantiate(newProjectile);
        projectile.firingObject = this;

        if (projectile.muzzleFlashParticles != null)
        {
            ParticleSystem particles;
            if (projectile.muzzleFlashParticles.TryGetComponent<ParticleSystem>(out particles))
            {
                muzzleFlash = Instantiate(projectile.muzzleFlashParticles, muzzlePos).GetComponent<ParticleSystem>();
                muzzleFlash.transform.localPosition = Vector3.zero;
                muzzleFlash.transform.localRotation = Quaternion.identity;
                //muzzleFlash.transform.Rotate(0, 90, 0);
            }
            else
            {
                Debug.LogError("Invalid muzzle flash prefab");
            }
        }
        else
        {
            Destroy(muzzleFlash.gameObject);
        }

        if (projectile.impactParticles != null)
        {
            PooledParticle particle;
            if (projectile.impactParticles.TryGetComponent<PooledParticle>(out particle))
            {
                impactPrefab = projectile.impactParticles;
            }
            else
            {
                Debug.LogError("Invalid impact prefab");
            }

        }
        else
        {
            impactPrefab = null;
        }

        ClearImpactPool();

        //if (projectile.weapon != null)
        //{
        //    weaponObj = Instantiate(projectile.weapon);
        //}
        
        projectile.Ready();
    }

    public void ShowImpact(Vector3 pos, Quaternion rot)
    {
        if (impactPrefab == null) return;

        PooledParticle vfx = null;
        for (int i = 0; i < impactPool.Count; i++)
        {
            if (impactPool[i].AvailableForPool())
            {
                vfx = impactPool[i];
                break;
            }
        }

        if (vfx == null)
        {
            vfx = Instantiate(impactPrefab, transform).GetComponent<PooledParticle>();
            impactPool.Add(vfx);
        }

        vfx.transform.position = pos;
        vfx.transform.rotation = rot;

        //PooledParticle part;
        //if (vfx.TryGetComponent<PooledParticle>(out part))
        //{
            vfx.StartPooledParticle();
            //vfx.transform.Rotate(-90, 0, 0);
        //}
    }

    private void ClearImpactPool()
    {
        if (impactPool.Count > 0)
        {
            for (int i = 0; i < impactPool.Count; i++)
            {
                //PooledParticle part;
                //if (impactPool[i].TryGetComponent<PooledParticle>(out part))
                //{
                impactPool[i].TryClearParticles();
                //}
                //else
                //{
                //    Destroy(impactPool[i]);
                //}
            }
        }

        impactPool.Clear();
    }
}
