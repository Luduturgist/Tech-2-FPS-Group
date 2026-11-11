using System;
using UnityEngine;

public class SteamContainer : MonoBehaviour
{
    public event Action Depleted;

    [SerializeField] public float maxSteam;
    [SerializeField] float startingSteam = -1;
    [SerializeField] float drainSpeed_Base = 0.5f;
    [SerializeField] float drainSpeed_Damaged = 1;

    [NonSerialized] public float drainMultiplier_Health = 0f;
    

    public float steamAmount { get; private set; }
    public static SteamContainer PlayerSteam;

    PlayerMovement movement;
    PlayerFire firing;


    void Start()
    {
        movement = GetComponent<PlayerMovement>();
        firing = GetComponent<PlayerFire>();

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
        DrainSteam(Time.deltaTime * (drainSpeed_Base + (drainMultiplier_Health * drainSpeed_Damaged)));
    }

    public virtual void RefillSteam(float amount)
    {
        steamAmount += amount;
        if (steamAmount > maxSteam)
        {
            steamAmount = maxSteam;
        }
        UpdateFireRate();
    }

    public virtual void DrainSteam(float amount)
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
        UpdateFireRate();
    }

    void UpdateFireRate()
    {
        float mult = steamAmount / maxSteam;

        firing.firingMult = mult;
        movement.steamSprintMultiplier = mult;
    }
}
