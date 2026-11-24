using System;
using System.Collections.Generic;
using UnityEngine;

public class Interact_CatDen : Interactable
{
    public Transform target;
    [SerializeField] GameObject catFX;
    [SerializeField] bool singleUse = true;
    public bool denIsOpen = true;

    static List<Interact_CatDen> Dens = new List<Interact_CatDen>();
    Interact_CatDen interact;
    [NonSerialized] public bool expended = false;

    [NonSerialized] public bool hidingCat = false;

    public bool CanTakeCat => denIsOpen && !hidingCat && (!singleUse || !expended);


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

    public static Interact_CatDen FindClosestDen(Vector3 start)
    {
        return RoomShell.CurrentRoom.contents.FindClosestDen(start);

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

        if (CatMovement.TargetDen == this && other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent<CatMovement>(out foundCat))
        {
            foundCat.PickupCat();
            ShowHidingCat(true);
            expended = true;
        }
    }

    public void ShowHidingCat(bool value)
    {
        catFX.SetActive(value);
        hidingCat = value;
        interact.available = value;
    }
}
