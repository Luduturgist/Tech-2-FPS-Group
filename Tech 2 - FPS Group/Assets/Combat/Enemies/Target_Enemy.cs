using System;
using UnityEngine;

public class Target_Enemy : CombatTarget
{
    [SerializeField] int maxHealth = 3;
    [SerializeField] GameObject deathDrop;
    [SerializeField] Transform dropPos;
    int health;
    EnemyFollow enemy;

    protected override void Start()
    {
        base.Start();
        health = maxHealth;
        enemy = GetComponent<EnemyFollow>();
        if (dropPos == null)
        {
            dropPos = transform;
        }
    }

    protected override void ProcessDamage(int damage)
    {
        if (health > 0)
        {
            health -= damage;
            if (health <= 0)
            {
                KillEnemy();
            }
        }

        enemy.TriggerAggro();
    }

    void KillEnemy()
    {
        if (health != int.MinValue)
        {
            health = int.MinValue;
            if (deathDrop != null)
            {
                GameObject drop = Instantiate(deathDrop, transform.parent);
                drop.transform.position = dropPos.position;
            }
            enemy.EnemyDeath();
        }
    }
        
}
