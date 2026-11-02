using UnityEngine;

public class SteamFlashlight : MonoBehaviour
{
    [SerializeField] SteamContainer steam;
    [SerializeField] Light flashlight;
    [SerializeField] float dimThreshold = 4f;
    [SerializeField] float dimMultiplier = 0.6f;

    [Space]

    [SerializeField] float cutoffThreshold = 2f;

    float startingIntensity;

    private void Start()
    {
        startingIntensity = flashlight.intensity;
    }

    private void Update()
    {
        CheckSteam();
    }

    public void CheckSteam()
    {


        if (steam.steamAmount < dimThreshold)
        {
            if (steam.steamAmount < cutoffThreshold)
            {
                flashlight.intensity = 0;
            }
            else
            {
                //float t = Mathf.Lerp(0, dimThreshold - cutoffThreshold, steam.steamAmount - cutoffThreshold / dimThreshold - cutoffThreshold) / dimThreshold;
                //flashlight.intensity = (dimMultiplier + ( t * (1 - dimMultiplier))) * startingIntensity;

                float t = (steam.steamAmount - cutoffThreshold) / (dimThreshold - cutoffThreshold);
                flashlight.intensity = Mathf.Lerp(dimMultiplier, 1, t) * startingIntensity;

                //float t = Mathf.Clamp((steam.steamAmount - dimThreshold) / (offThreshold - dimThreshold), 0, 1);
                //flashlight.intensity = dimMultiplier * startingIntensity - (startingIntensity - dimMultiplier * startingIntensity) * t;
            }
        }
        else
        {
            flashlight.intensity = startingIntensity;
        }
    }
}
