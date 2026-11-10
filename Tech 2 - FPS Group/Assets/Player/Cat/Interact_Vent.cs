using UnityEngine;

public class Interact_Vent : Interactable
{
    CatDen den;

    protected override void ProcessInteraction()
    {
        PlayerCat.PlayerHeldCat.PickupCat();
        den.ShowHidingCat(false);
    }

    private void Start()
    {
        den = GetComponent<CatDen>();
    }


}
