using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Splines;

public class SteamCloud : MonoBehaviour
{
    [SerializeField] float lifetime = 5;
    [SerializeField] public float steamCharge = 5;
    [SerializeField] ParticleSystem particles;
    [SerializeField] Light light;
    [SerializeField] LensFlareComponentSRP lensFlare;
    [SerializeField] AnimationCurve fadeCurve;

    float timer;
    bool collected = false;
    float startingLightIntensity;
    float startingParticleEmission;
    float startingFlareScale;
    float startingFlareIntensity;

    void Start()
    {
        timer = lifetime;
        startingLightIntensity = light.intensity;
        startingParticleEmission = particles.emission.rateOverTimeMultiplier;
        startingFlareIntensity = lensFlare.intensity;
        startingFlareScale = lensFlare.scale;
    }

    void Update()
    {
        if (timer <= 0)
        {
            return;
        }

        timer -= Time.deltaTime;

        float mult = AttenuatedOverTime(timer / lifetime);

        light.intensity = startingLightIntensity * mult;
        var emission = particles.emission;
        emission.rateOverTime = startingParticleEmission * mult;
        lensFlare.intensity = startingFlareIntensity * mult;
        lensFlare.scale = startingFlareScale * mult;

        if (timer <= 0)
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
        //Debug.Log("Steamed");


        if (!collected)
        {
            collected = true;
            if (steam != null)
            {
                steam.RefillSteam(steamCharge * AttenuatedOverTime(timer / lifetime));
            }

            lensFlare.gameObject.SetActive(false);
            light.gameObject.SetActive(false);
            particles.Stop();

            yield return new WaitUntil(() => !particles.IsAlive());

            Destroy(gameObject);
        }
        
    }

    float AttenuatedOverTime(float value)
    {
        float evaluate = fadeCurve.Evaluate(value);
        return evaluate;
    }
}
