using System;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

public class Target_Player : CombatTarget
{
    [SerializeField] PlayerCat cat;
    [SerializeField] int maxHealth;
    [SerializeField] float steamDrainMultiplier = 1f;
    [SerializeField] SteamContainer steam;
    // [SerializeField] AnimationCurve drainCurve;
    
    int health;

    void Start()
    {
        health = maxHealth;
    }

    protected override void ProcessDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            PlayerMovement.Instance.Die();
            return;
        }
        
        float scale = health / maxHealth;
        steam.drainMultiplier_Health = Mathf.Lerp(1, steamDrainMultiplier, scale);

        if (cat.holdingCat)
        {
            cat.DropCat();
        }
    }
}
