using UnityEngine;

[ExecuteAlways]
public class LightMultiplier : MonoBehaviour
{
    public float multiplier = 1f;
    float startingIntensity;
    Light light;

    private void Start()
    {
        light = GetComponent<Light>();
        startingIntensity = light.intensity;
    }

    private void Update()
    {
        light.intensity = startingIntensity * multiplier;
    }
}
