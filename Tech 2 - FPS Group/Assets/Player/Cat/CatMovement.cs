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

    public static void ResetCat(Vector3 pos, Vector3 target)
    {
        localCat.SpawnCat(pos, target);
    }

    void SpawnCat(Vector3 pos, Vector3 target)
    {
        gameObject.SetActive(true);
        transform.position = pos;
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
