using NUnit.Framework;
using System.Collections;
using UnityEngine;

public class Interact_Door : Interactable
{
    [Header("Stats")]
    [SerializeField] float steamCost = 1;
    [SerializeField] float openTimer = 2;

    [Header("References")]
    [SerializeField] GameObject unlockFX;
    [SerializeField] GameObject openMesh;
    [SerializeField] GameObject closedMesh;

    bool open;
    int locks = 0;

    private void Start()
    {
        unlockFX.SetActive(locks > 0);
        //available = !locked;
        available = true;
        CloseDoor();
    }

    public void UnlockDoor()
    {
        if (--locks <= 0)
        {
            unlockFX.SetActive(true);
        }
    }

    public void LockDoor()
    {
        if (locks <= 0)
        {
            unlockFX.SetActive(false);
        }

        locks += 1;
        
    }

    protected override void ProcessInteraction()
    {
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
        if (locks > 0 && !SteamContainer.PlayerSteam.DrainSteam(steamCost)) return;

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
        available = true;
        if (locks > 0)
        {
            LockDoor();
        }
        else
        {
            UnlockDoor();
        }
    }
}
