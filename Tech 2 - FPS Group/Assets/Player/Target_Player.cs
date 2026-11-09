using UnityEngine;

public class Target_Player : CombatTarget
{
    [SerializeField] PlayerCat cat;

    protected override void ProcessDamage(int damage)
    {
        if (cat.holdingCat)
        {
            cat.DropCat();
        }
    }
}
