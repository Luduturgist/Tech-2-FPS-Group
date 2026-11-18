using NUnit.Framework;
using System;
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

    [NonSerialized] public RoomShell roomA;
    [NonSerialized] public RoomShell roomB;

    public bool IsEdge => roomB == null;
    public RoomShell GetOtherRoom(RoomShell from) => from == roomA ? roomB : roomA;
    public static RoomShell CurrentRoom;


    bool open;
    int locks = 0;

    public void DoorInit()
    {
        //available = !locked;
        CloseDoor(true);
        unlockFX.SetActive(locks > 0 && !IsEdge);
        Debug.Log(!IsEdge);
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
        if (!open && !IsEdge)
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
        if (!IsEdge)
        {
            roomA.gameObject.SetActive(true);
            roomB.gameObject.SetActive(true);
        }
    }

    IEnumerator DelayClose()
    {
        yield return new WaitForSeconds(openTimer);
        CloseDoor();
    }

    public void CloseDoor(bool init = false)
    {
        closedMesh.SetActive(true);
        openMesh.SetActive(false);
        open = false;
        available = !IsEdge;
        if (locks > 0)
        {
            LockDoor();
        }
        else
        {
            UnlockDoor();
        }

        if (!roomA || !roomB) return;

        float distanceToA = (PlayerMovement.Instance.transform.position - roomA.transform.position).magnitude;
        float distanceToB = (PlayerMovement.Instance.transform.position - roomB.transform.position).magnitude;

        if (distanceToA < distanceToB)
        {
            roomB.gameObject.SetActive(false);
            CurrentRoom = roomA;
        }
        else if (distanceToB < distanceToA)
        {
            roomA.gameObject.SetActive(false);
            CurrentRoom = roomB;
        }

    }
}
