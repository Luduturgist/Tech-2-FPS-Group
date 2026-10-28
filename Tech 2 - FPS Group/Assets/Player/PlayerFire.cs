using UnityEngine;

public class PlayerFire : FiringObject
{
    [Header("Reference")]
    public InputReader reader;

    private void OnEnable()
    {
        reader.FireEvent += TriggerFire;
    }

    public void TriggerFire()
    {
        ObjectFire();
    }
}
