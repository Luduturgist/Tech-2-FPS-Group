using Microsoft.Extensions.DependencyInjection;
using UnityEngine;

public class Enemy_Turret : EnemyFollow
{
    [SerializeField] Firing_Turret turret;

    protected override void ProcessAttack()
    {
        turret.active = true;
    }
}
