using System;
using UnityEngine;

public class SteamContainer : MonoBehaviour
{
    public event Action Depleted;

    [SerializeField] public float maxSteam;
    [SerializeField] float startingSteam = -1;
    [SerializeField] float drainSpeed = 1;

    [NonSerialized] public float drainMultiplier_Cat;
    [NonSerialized] public float drainMultiplier_Health;
    

    public float steamAmount { get; private set; }
    public static SteamContainer PlayerSteam;

    void Start()
    {
        PlayerMovement p;
        if (TryGetComponent<PlayerMovement>(out p))
        {
            PlayerSteam = this;
        }

        if (startingSteam < 0)
        {
            steamAmount = maxSteam;
        }

        else if (startingSteam > 0)
        {
            steamAmount = startingSteam;
        }
    }

    void Update()
    {
        DrainSteam(Time.deltaTime * drainSpeed * drainMultiplier_Cat * drainMultiplier_Health);
    }

    public void RefillSteam(float amount)
    {
        steamAmount += amount;
        if (steamAmount > maxSteam)
        {
            steamAmount = maxSteam;
        }
    }

    public void DrainSteam(float amount)
    {
        if (steamAmount > 0)
        {
            steamAmount -= amount;
            if (steamAmount <= 0)
            {
                steamAmount = 0;
                Depleted?.Invoke();
            }
        }
        
    }
}
