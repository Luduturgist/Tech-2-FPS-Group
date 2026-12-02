using Microsoft.Extensions.DependencyInjection;
using UnityEngine;

public class Enemy_Turret : EnemyFollow
{
    [SerializeField] Firing_Turret turret;

    protected override void Update()
    {
        base.Update();
        turret.active = aggro;
    }
}
