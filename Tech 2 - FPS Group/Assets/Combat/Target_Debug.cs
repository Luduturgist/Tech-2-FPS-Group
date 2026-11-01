using UnityEngine;

public class Target_Debug : CombatTarget
{
    protected override void ProcessDamage(int damage)
    {
        Debug.Log(name + ": ow " + damage);
        
    }
}
