using System;
using System.Collections.Generic;
using UnityEngine;

public class Interact_CatDen : Interactable
{
    [SerializeField] Transform target;
    [SerializeField] GameObject catFX;
    [SerializeField] bool singleUse = true;
    [NonSerialized] public bool denIsOpen = false;

    static List<Interact_CatDen> Dens = new List<Interact_CatDen>();
    Interact_CatDen interact;
    [NonSerialized] public bool expended = false;

    [NonSerialized] public bool hidingCat = false;

    public bool CanTakeCat => !hidingCat && (!singleUse || !expended);


    protected override void ProcessInteraction()
    {
        TakeCat();
    }

    public void TakeCat()
    {
        PlayerCat.PlayerHeldCat.PickupCat();
        ShowHidingCat(false);
        expended = true;
    }

    private void Start()
    {
        interact = GetComponent<Interact_CatDen>();
        if (denIsOpen)
        {
            Dens.Add(this);
        }

    }

    public static Vector3 FindClosestDen(Vector3 start)
    {
        return RoomShell.CurrentRoom.contents.vent.target.position;

        //Vector3 final = Vector3.positiveInfinity;

        //if (Dens.Count > 0)
        //{
        //    foreach (CatDen den in Dens)
        //    {
        //        float distance = Vector3.Distance(start, den.transform.position);
        //        if (distance < Vector3.Distance(start, final))
        //        {
        //            final = den.target.position;
        //        }
        //    }
        //}
        //else
        //{
        //    final = start;
        //}

        //return final;
    }

    private void OnTriggerEnter(Collider other)
    {
        CatMovement foundCat;

        if (other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent<CatMovement>(out foundCat))
        {
            foundCat.PickupCat();
            ShowHidingCat(true);
        }
    }

    public void ShowHidingCat(bool value)
    {
        catFX.SetActive(value);
        hidingCat = value;
        interact.available = value;
    }
}
