using System;
using UnityEngine;

public class SteamContainer : MonoBehaviour
{
    public event Action Depleted;

    [SerializeField] public float maxSteam;
    [SerializeField] float startingSteam = -1;
    [SerializeField] float drainSpeed_Base = 0.5f;
    [SerializeField] float drainSpeed_Damaged = 1;
    [SerializeField] float depletedDamageInterval = 1;

    [NonSerialized] public float drainMultiplier_Health = 0f;
    

    public float steamAmount { get; private set; }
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
        if (steamAmount > 0)
        {
            float drain = catMultiplier * Time.deltaTime * (drainSpeed_Base + (drainMultiplier_Health * drainSpeed_Damaged));

            DrainSteam(drain);
            //Debug.Log("Draining " + drain);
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

    public virtual void RefillSteam(float amount)
    {
        steamAmount += amount;
        if (steamAmount > maxSteam)
        {
            steamAmount = maxSteam;
        }
        UpdateFireRate();
    }

    public virtual bool DrainSteam(float amount)
    {
        bool failed = false;

        if (steamAmount > 0)
        {
            steamAmount -= amount;
            if (steamAmount <= 0)
            {
                if (steamAmount < 0)
                {
                    failed = true;
                }
                steamAmount = 0;
                Depleted?.Invoke();
            }
        }

        UpdateFireRate();
        return !failed;
    }

    void UpdateFireRate()
    {
        float mult = steamAmount / maxSteam;

        firing.firingMult = mult;
        movement.steamSprintMultiplier = mult;
    }
}
