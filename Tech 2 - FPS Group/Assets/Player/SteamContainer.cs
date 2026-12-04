using System;
using UnityEngine;

public class SteamContainer : MonoBehaviour
{
    [Header("Steam Container")]


    [SerializeField] public float maxSteam;
    [SerializeField] protected float startingSteam = -1;
    

    public float steamAmount { get; protected set; }
    protected float drainMultiplier;
    public Action<float> SteamUpdated;



    protected virtual void Update()
    {
        if (steamAmount > 0)
        {
            float drain = drainMultiplier * Time.deltaTime;

            DrainSteam(drain);
            //Debug.Log("Draining " + drain);
        }
        
    }

    public virtual void RefillSteam(float amount)
    {
        steamAmount += amount;
        if (steamAmount > maxSteam)
        {
            steamAmount = maxSteam;
        }
        SteamUpdated?.Invoke(steamAmount);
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
            }
            if (amount > 0)
            {
                SteamUpdated?.Invoke(steamAmount);
            }
        }
        return !failed;
    }

}
