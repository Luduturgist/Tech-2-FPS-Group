using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class CombatParticles : MonoBehaviour
{
    public Action<CombatTarget, Vector3, Vector3, Vector3> Impacted;
    [NonSerialized] public ParticleSystem particles;

    private void Start()
    {
        particles = GetComponent<ParticleSystem>();
    }
    private void OnParticleCollision(GameObject other)
    {
        List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();


        int numCollisionEvents = particles.GetCollisionEvents(other, collisionEvents);

        for (int i = 0; i < numCollisionEvents; i++)
        {
            //Vector3 impactPoint = collisionEvents[i].intersection; // Exact world hit position
            //Vector3 surfaceNormal = collisionEvents[i].normal;     // Surface direction at impact
            //Vector3 hitVelocity = collisionEvents[i].velocity;     // Particle velocity on hit

            // Example: spawn a decal or hit spark at the exact impact point
            // Instantiate(hitVfxPrefab, impactPoint, Quaternion.LookRotation(surfaceNormal));

            if (CombatTarget.CheckForTarget(other, out CombatTarget target))
            {
                Impacted?.Invoke(target, collisionEvents[i].intersection, collisionEvents[i].normal, collisionEvents[i].velocity.normalized);
            }
        }

        
    }

    
}
