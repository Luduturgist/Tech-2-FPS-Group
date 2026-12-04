using System;
using UnityEngine;

public class Steam_Player : SteamContainer
{
    [Header("Player Steam")]

    [SerializeField] float drainSpeed_Base = 0.5f;
    [SerializeField] float drainSpeed_Damaged = 1;
    [SerializeField] float depletedDamageInterval = 1;

    [NonSerialized] public float drainMultiplier_Health = 0f;

    public static SteamContainer PlayerSteam;

    PlayerMovement movement;
    PlayerFire firing;
    Target_Player playerHealth;
    [NonSerialized] public float catMultiplier = 1;
    float damageTimer = 0;


    void Start()
    {
        movement = GetComponent<PlayerMovement>();
        firing = GetComponent<PlayerFire>();
        playerHealth = GetComponent<Target_Player>();

        if (TryGetComponent<PlayerMovement>(out PlayerMovement p) && p == PlayerMovement.Instance)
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

    protected override void Update()
    {
        drainMultiplier = (drainSpeed_Base + (drainMultiplier_Health * drainSpeed_Damaged)) * catMultiplier;
        base.Update();

        if (steamAmount > 0)
        {
            damageTimer = depletedDamageInterval;
        }
        else if (maxSteam > 0 && !PlayerCat.PlayerHeldCat.holdingCat)
        {
            damageTimer -= Time.deltaTime;
            if (damageTimer <= 0)
            {
                Debug.Log("ow");
                damageTimer += depletedDamageInterval;
                playerHealth.TakeDamage(1);
            }
        }
        else
        {
            damageTimer = depletedDamageInterval;
        }
    }

    void UpdateFireRate()
    {
        float mult = steamAmount / maxSteam;

        firing.firingMult = mult;
        movement.steamSprintMultiplier = mult;
    }
}
