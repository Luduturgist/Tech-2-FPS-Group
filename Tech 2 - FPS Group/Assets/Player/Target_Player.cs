using UnityEngine;

public class Target_Player : CombatTarget
{
    [SerializeField] PlayerCat cat;

    protected override void ProcessDamage(int damage)
    {
        if (cat.holdingCat)
        {
            cat.DropCat();
            Vector3 target = transform.position + PlayerMovement.Instance.rootPivot.forward * -10;
            CatMovement.ResetCat(transform.position, target);
        }
    }
}
