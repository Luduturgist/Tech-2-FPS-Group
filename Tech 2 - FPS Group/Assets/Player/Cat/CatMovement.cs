using UnityEngine;
using UnityEngine.AI;
using static UnityEditor.PlayerSettings;

public class CatMovement : MonoBehaviour
{
    [SerializeField] GameObject sitting;
    [SerializeField] GameObject running;

    NavMeshAgent nav;

    static CatMovement localCat;

    private void Start()
    {
        nav = GetComponent<NavMeshAgent>();
        localCat = this;
    }

    public static void ResetCat(Vector3 pos, bool overrideDestination = false, Vector3 destination = new Vector3(), bool freezeCat = false)
    {
        if (!overrideDestination)
        {
            destination = Interact_CatDen.FindClosestDen(pos);
        }
        
        if (destination == pos)
        {
            destination = pos + PlayerMovement.Instance.rootPivot.forward * -10;
        }

        localCat.nav.enabled = !freezeCat;
        localCat.SpawnCat(pos, destination, !freezeCat);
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
    }
}
