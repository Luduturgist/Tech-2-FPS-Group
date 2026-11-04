using UnityEngine;

public class Interact_SecurityTerminal : Interactable
{
    [Header("Terminal Settings")]
    [SerializeField] float steamThreshold = 10;
    [SerializeField] MeshRenderer indicator;
    [SerializeField] Material friendly;


    protected override void ProcessInteraction()
    {
        if (SteamContainer.PlayerSteam.steamAmount >= steamThreshold)
        {
            Enemy_Bomber.FriendlyOverride();
            available = false;
            indicator.material = friendly;
            SteamContainer.PlayerSteam.DrainSteam(steamThreshold);
        }
    }
}
