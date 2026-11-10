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

    public static void ResetCat(Vector3 pos)
    {
        Vector3 destination = CatDen.FindClosestDen(pos);

        if (destination == pos)
        {
            destination = pos + PlayerMovement.Instance.rootPivot.forward * -10;
        }

        localCat.SpawnCat(pos, destination);
    }

    void SpawnCat(Vector3 pos, Vector3 target)
    {
        transform.position = pos;
        gameObject.SetActive(true);
        nav.destination = target;

        Vector3 lookAt = target;
        target.y = transform.position.y;
        transform.LookAt(lookAt);
    }

    public void PickupCat()
    {
        gameObject.SetActive(false);
    }
}
