using UnityEngine;

public class Interact_Refill : Interactable
{
    [SerializeField] float amount = 1;

    protected override void ProcessInteraction()
    {
        FillSteam(PlayerMovement.Instance.GetComponent<SteamContainer>());
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(triggered);
        if (other.TryGetComponent<SteamContainer>(out SteamContainer steam))
        {
            FillSteam(steam);
        }
    }

    public void FillSteam(SteamContainer steam)
    {
        steam.RefillSteam(amount);

        Destroy(gameObject);
    }
}
