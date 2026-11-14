using UnityEngine;

public class Room : MonoBehaviour
{
    [SerializeField] Interact_Door[] doors;
    public void Lockdown()
    {
        foreach (var door in doors)
        {
            door.CloseDoor();
            door.locked = true;
        }
    }

    public void ReleaseLockdown()
    {
        foreach (var door in doors)
        {
            door.locked = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody.tag == "Player")
        {
            Lockdown();
        }
    }
}
