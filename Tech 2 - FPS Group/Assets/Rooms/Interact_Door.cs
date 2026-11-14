using NUnit.Framework;
using System.Collections;
using UnityEngine;

public class Interact_Door : Interactable
{
    [Header("Stats")]
    [SerializeField] public bool locked = false;
    [SerializeField] float steamCost = 1;
    [SerializeField] float openTimer = 2;

    [Header("References")]
    [SerializeField] GameObject unlockFX;
    [SerializeField] GameObject openMesh;
    [SerializeField] GameObject closedMesh;

    bool open;

    private void Start()
    {
        unlockFX.SetActive(locked);
        available = !locked;
        CloseDoor();
    }

    public void UnlockDoor(bool locking = false)
    {
        locked = locking;
        available = !locking;
        unlockFX.SetActive(!locking);
    }

    protected override void ProcessInteraction()
    {
        if (locked) return;

        if (!open)
        {
            OpenDoor();
        }
        //else
        //{
        //    CloseDoor();
        //}
    }

    public void OpenDoor()
    {
        if (!SteamContainer.PlayerSteam.DrainSteam(steamCost)) return;

        closedMesh.SetActive(false);
        openMesh.SetActive(true);
        open = true;
        available = false;
        StartCoroutine(DelayClose());
    }

    IEnumerator DelayClose()
    {
        yield return new WaitForSeconds(openTimer);
        CloseDoor();
    }

    public void CloseDoor()
    {
        closedMesh.SetActive(true);
        openMesh.SetActive(false);
        open = false;
        available = !locked;
        UnlockDoor(locked);
    }
}
