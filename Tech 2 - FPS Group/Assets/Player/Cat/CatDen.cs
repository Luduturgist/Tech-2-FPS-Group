using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CatDen : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] GameObject catFX;

    static List<CatDen> Dens = new List<CatDen>();
    Interact_Vent interact;

    bool hidingCat = false;

    private void OnEnable()
    {
        Dens.Add(this);
    }

    private void OnDisable()
    {
        Dens.Remove(this);
    }

    private void Start()
    {
        interact = GetComponent<Interact_Vent>();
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
