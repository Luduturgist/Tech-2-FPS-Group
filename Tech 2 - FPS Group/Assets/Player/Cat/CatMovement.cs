using UnityEngine;
using UnityEngine.AI;
using static UnityEditor.PlayerSettings;

public class CatMovement : MonoBehaviour
{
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
            destination = CatDen.FindClosestDen(pos);
        }
        
        if (destination == pos)
        {
            destination = pos + PlayerMovement.Instance.rootPivot.forward * -10;
        }

        localCat.nav.enabled = !freezeCat;
        localCat.SpawnCat(pos, destination, !freezeCat);
    }

    void SpawnCat(Vector3 pos, Vector3 target, bool setDestination)
    {
        transform.position = pos;
        gameObject.SetActive(true);
        if (setDestination)
        {
            nav.destination = target;
        }

        Vector3 lookAt = target;
        target.y = transform.position.y;
        transform.LookAt(lookAt);
    }

    public void PickupCat()
    {
        gameObject.SetActive(false);
    }
}
