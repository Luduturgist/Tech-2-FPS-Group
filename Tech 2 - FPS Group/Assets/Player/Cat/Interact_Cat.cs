using UnityEngine;

public class Interact_Cat : Interactable
{
    [SerializeField] CatMovement catMovement;

    protected override void ProcessInteraction()
    {
        base.Start();
        catMovement.PickupCat();
        PlayerCat.PlayerHeldCat.PickupCat();
        triggered.RemoveAllListeners();
    }
}
