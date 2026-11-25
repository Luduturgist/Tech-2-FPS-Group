using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class Target_Player : CombatTarget
{
    [Header("Stats")]
    [SerializeField] int maxHealth = 6;
    [SerializeField] int crackInterval = 2;

    [Header("References")]
    [SerializeField] PlayerCat cat;
    [SerializeField] SteamContainer steam;
    [SerializeField] Image[] cracks;

    // [SerializeField] AnimationCurve drainCurve;

    int health;
    public bool damaged { get { return health < maxHealth; } }

    protected override void Start()
    {
        base.Start();
        health = maxHealth;
    }

    protected override void ProcessDamage(int damage)
    {
        if (health <= 0) return;

        health -= damage;
        //Debug.Log("ow " + damage + ", " + "health");
        //Debug.Log("Ow " + health);

        UpdateCracks();

        if (health <= 0)
        {
            PlayerMovement.Instance.Die();
            return;
        }
        
        if (cat.holdingCat)
        {
            cat.DropCat();
        }
    }

    public void Heal(int amount = 1)
    {
        health += amount;
        if (health > maxHealth)
        {
            health = maxHealth;
        }
        UpdateCracks();
    }

    public void UpdateCracks()
    {
        float scale = health / maxHealth;
        steam.drainMultiplier_Health = 1 - scale;


        if (cracks.Length <= 0) return;

        int dmg = maxHealth - health;

        for (int i = 0; i < cracks.Length; i++)
        {
            cracks[i].gameObject.SetActive(dmg > 0);
            dmg -= crackInterval;
        }
    }
}
