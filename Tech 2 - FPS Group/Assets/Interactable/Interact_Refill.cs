using UnityEngine;

public class Interact_Refill : Interactable
{
    [SerializeField] float amount = 1;

    protected override void ProcessInteraction()
    {
        PlayerMovement.Instance.GetComponent<SteamContainer>().RefillSteam(amount);
    }
}
