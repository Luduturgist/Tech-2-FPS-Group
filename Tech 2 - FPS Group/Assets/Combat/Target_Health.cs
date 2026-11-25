using UnityEngine;
using UnityEngine.Events;

public class Target_Health : CombatTarget
{
    public UnityEvent DeathEvent;

    [SerializeField] float maxHealth = 5;
    [SerializeField] GameObject deathDrop;

    protected override void Start()
    {
        health = maxHealth;
    }

    public float health {  get; private set; }

    protected override void ProcessDamage(int damage)
    {
        if (health > 0)
        {
            health -= damage;
            if (health <= 0)
            {
                health = 0;
                DeathEvent?.Invoke();
                if (deathDrop != null)
                {
                    Instantiate(deathDrop, transform.parent);
                }
            }
        }
        
    }
}
