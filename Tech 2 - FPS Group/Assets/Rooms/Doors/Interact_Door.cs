using System;
using System.Collections;
using UnityEngine;

[System.Serializable] public struct RoomIndicators
{
    public GameObject lockIndicator;
    public GameObject hazardIndicator;
}

public class Interact_Door : Interactable
{
    [Header("Stats")]
    [SerializeField] float steamCost = 1;
    [SerializeField] float openTimer = 2;

    [Header("References")]
    [SerializeField] GameObject unlockFX;
    [SerializeField] GameObject hazardFX;
    [SerializeField] GameObject openGO;
    [SerializeField] GameObject closedGO;
    [SerializeField] GameObject sealedGO;
    [SerializeField] Material openedMat;
    [SerializeField] MeshRenderer signalMesh;
    [SerializeField] GameObject unavailableGO;
    [SerializeField] GameObject recentGO;

    [NonSerialized] public RoomShell roomA;
    [NonSerialized] public RoomShell roomB;

    //[SerializeField] RoomIndicators IndicatorA;
    //[SerializeField] RoomIndicators IndicatorB;

    public bool IsEdge => roomB == null;
    public RoomShell GetOtherRoom(RoomShell from) => from == roomA ? roomB : roomA;
    static Action NewDoor;


    bool open = false;
    int hazards = 0;
    bool locked = false;
    [SerializeField] Animator animator;

    void Update()
    {
        if (open)
        {
            float distanceToA = (PlayerMovement.Instance.transform.position - roomA.transform.position).magnitude;
            float distanceToB = (PlayerMovement.Instance.transform.position - roomB.transform.position).magnitude;

            if (distanceToA <= distanceToB)
            {
                RoomShell.CurrentRoom = roomA;
            }
            else
            {
                RoomShell.CurrentRoom = roomB;
            }
        }
    }

    private void OnDestroy()
    {
        NewDoor -= ResetDoor;
    }

    void ResetDoor()
    {
        recentGO.SetActive(false);
    }

    public void DoorInit()
    {
        NewDoor += ResetDoor;
        //available = !locked;
        SealDoor(true);
        unlockFX.SetActive(!locked && !IsEdge);
        //Debug.Log(!IsEdge);
        available = !locked && !IsEdge;
        hazardFX.SetActive(hazards > 0);
        showDisabledText = !IsEdge;
        unavailableGO.SetActive(IsEdge);
        recentGO.SetActive(false);

        //gameObject.SetActive(!disableIfEdge || !IsEdge);
    }

    public void RegisterHazard()
    {
        hazards += 1;
        if (hazards > 0)
        {
            hazardFX.SetActive(true);
        }
    }

    public void ClearHazard()
    {
        if (--hazards <= 0)
        {
            hazardFX.SetActive(true);
        }
    }

    public void LockDoor(bool locking = true)
    {
        locked = locking;
        available = !locking && !IsEdge;
        unlockFX.SetActive(!locking && !IsEdge);
        TryCloseDoor();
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
        if (hazards > 0 && !Steam_Player.PlayerSteam.DrainSteam(steamCost)) return;

        closedGO.SetActive(false);
        sealedGO.SetActive(false);
        openGO.SetActive(true);
        open = true;
        available = false;
        showDisabledText = false;
        animator.SetBool("Open", true);

        
        StartCoroutine(DelayClose());
        if (!IsEdge)
        {
            roomA.gameObject.SetActive(true);
            roomB.gameObject.SetActive(true);
        }

        NewDoor.Invoke();
        recentGO.SetActive(true);
    }

    IEnumerator DelayClose()
    {
        yield return new WaitForSeconds(openTimer);
        TryCloseDoor();
    }

    public void TryCloseDoor()
    {
        if (!open) return;

        animator.SetBool("Open", false);
        openGO.SetActive(false);
        closedGO.SetActive(true);
        signalMesh.material = openedMat;
        open = false;
        available = false;
    }

    public void AnimatorClosed()
    {
        SealDoor();
    }

    public void SealDoor(bool init = false)
    {
        sealedGO.SetActive(true);
        available = !locked;
        showDisabledText = !IsEdge;

        if (!roomA || !roomB || init) return;

        float distanceToA = (PlayerMovement.Instance.transform.position - roomA.transform.position).magnitude;
        float distanceToB = (PlayerMovement.Instance.transform.position - roomB.transform.position).magnitude;

        if (distanceToA < distanceToB)
        {
            roomB.gameObject.SetActive(false);
            RoomShell.CurrentRoom = roomA;
        }
        else
        {
            roomA.gameObject.SetActive(false);
            RoomShell.CurrentRoom = roomB;
        }
    }
}
