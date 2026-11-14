using System;
using Unity.VisualScripting;
using UnityEngine;

public class SafeRoomTerminal : Interactable
{
    [SerializeField] float refill = 3;
    [SerializeField] ParticleSystem particles;
    [NonSerialized] public Room parentRoom;

    private void Start()
    {
        if (parentRoom == null)
        {
            parentRoom = transform.parent.parent.GetComponent<Room>();
        }
    }

    protected override void ProcessInteraction()
    {
        parentRoom.ReleaseLockdown();
        SteamContainer.PlayerSteam.RefillSteam(refill);
        available = false;
        particles.Stop();
    }
}
