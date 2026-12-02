using System;
using System.Collections.Generic;
using UnityEngine;

public class ImpactParticles : MonoBehaviour
{
    public Action<CombatTarget> Impacted;
    ParticleSystem particles;

    private void Start()
    {
        particles = GetComponent<ParticleSystem>();
    }

    private void OnParticleTrigger()
    {
        List<ParticleSystem.Particle> impactedParticles = new List<ParticleSystem.Particle>();

        int numEnter = particles.GetTriggerParticles(
            ParticleSystemTriggerEventType.Enter,
            impactedParticles,
            out ParticleSystem.ColliderData colliderData
        );

        CombatTarget target;

        for (int i = 0; i < numEnter; i++)
        {
            int colliderCount = colliderData.GetColliderCount(i);

            for (int j = 0; j < colliderCount; j++)
            {
                Component hitCollider = colliderData.GetCollider(i, j);
                Debug.Log($"Particle {i} hit: {hitCollider.gameObject.name}");

                if (CheckForTarget(hitCollider.gameObject, out target))
                {
                    Impacted?.Invoke(target);
                }
            }
        }
    }

        bool CheckForTarget(GameObject other, out CombatTarget hit)
    {
        CombatTarget target;

        if (!other.TryGetComponent<CombatTarget>(out target))
        {
            if (!other.TryGetComponent<Collider>(out Collider collider) || !collider.attachedRigidbody.TryGetComponent<CombatTarget>(out target))
            {
                    hit = null;
                return false;
            }
        }

        hit = target;
        return true;
    }
}
