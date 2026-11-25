using UnityEngine;
using UnityEngine.AI;

public class CatMovement : MonoBehaviour
{
    [SerializeField] GameObject sitting;
    [SerializeField] GameObject running;

    NavMeshAgent nav;

    static CatMovement localCat;
    public static Interact_CatDen TargetDen = null;

    private void Start()
    {
        nav = GetComponent<NavMeshAgent>();
        localCat = this;
        gameObject.SetActive(false);
    }

    public static void ResetCat(Vector3 pos, bool freezeCat = false)
    {
        Interact_CatDen den = Interact_CatDen.FindClosestDen(pos);
        Vector3 destination;
        
        if (den != null)
        {
            destination = den.target.position;
            TargetDen = den;
        }
        else
        {
            destination = pos + PlayerMovement.Instance.rootPivot.forward * -10;
        }

        localCat.nav.enabled = !freezeCat;
        localCat.SpawnCat(pos, freezeCat ? pos : destination, !freezeCat);
    }

    void SpawnCat(Vector3 pos, Vector3 target, bool setDestination = true)
    {
        gameObject.SetActive(true);

        if (setDestination)
        {
            NavMesh.SamplePosition(pos, out NavMeshHit hit, 100, NavMesh.AllAreas);
            nav.Warp(hit.position);
            nav.SetDestination(target);
        }

        else
        {
            transform.position = pos;
        }

        Vector3 lookAt = target;
        target.y = transform.position.y;
        transform.LookAt(lookAt);

        sitting.SetActive(!setDestination);
        running.SetActive(setDestination);
    }

    public void PickupCat()
    {
        gameObject.SetActive(false);
        TargetDen = null;
    }
}
