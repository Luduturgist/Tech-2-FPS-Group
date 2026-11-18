using System;
using Unity.VisualScripting;
using UnityEngine;

public class SafeRoomTerminal : Interactable
{
    [SerializeField] float refill = 3;
    [SerializeField] ParticleSystem particles;
    public Room parentRoom;

    protected override void ProcessInteraction()
    {
        parentRoom.ReleaseLockdown();
        SteamContainer.PlayerSteam.RefillSteam(refill);
        available = false;
        particles.Stop();
    }
}
