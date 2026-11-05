using System.Collections;
using UnityEngine;

public class SteamCloud : MonoBehaviour
{
    [SerializeField] float lifetime = 5;
    [SerializeField] public float steamCharge = 5;
    [SerializeField] ParticleSystem particles;

    float timer;
    bool collected = false;

    void Start()
    {
        timer = lifetime;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if(timer <= 0)
        {
            StartCoroutine(CollectSteam(null));
        }
    }

    void OnTriggerEnter(Collider other)
    {
        SteamContainer steam;

        if (other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent<SteamContainer>(out steam))
        {
            StartCoroutine(CollectSteam(steam));
        }
    }

    IEnumerator CollectSteam(SteamContainer steam)
    {
        Debug.Log("Steamed");


        if (!collected)
        {
            collected = true;
            if (steam != null)
            {
                steam.RefillSteam(steamCharge);
            }

            particles.Stop();

            yield return new WaitUntil(() => !particles.IsAlive());

            Destroy(gameObject);
        }
        
    }
}
