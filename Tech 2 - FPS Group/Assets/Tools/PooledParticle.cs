using System.Collections;
using UnityEngine;

public class PooledParticle : MonoBehaviour
{
    ParticleSystem particles;
    bool markedForDeath = false;
    bool available = false;

    private void Start()
    {
        particles = GetComponent<ParticleSystem>();
    }

    public void StartPooledParticle()
    {
        if (particles == null) particles = GetComponent<ParticleSystem>();

        StartCoroutine(PlayPooledParticle());
    }

    private IEnumerator PlayPooledParticle()
    {
        particles.Play();
        yield return new WaitUntil(() => !particles.isPlaying);
        
        if (markedForDeath)
        {
            Destroy(gameObject);
        }
        else
        {
            available = true;
        }       
    }

    public void TryClearParticles()
    {
        if (particles.isPlaying)
        {
            markedForDeath = true;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool AvailableForPool()
    {
        return available;
    }
}
