using System.Collections;
using UnityEngine;

public class Room : MonoBehaviour
{
    public enum RoomType
    {
        Safe,
        Normal,
        Hard
    }

    [SerializeField] RoomType roomType;
    [SerializeField] Interact_Door[] doors;

    private void Start()
    {
        if (roomType == RoomType.Safe || roomType == RoomType.Hard)
        {
            Lockdown();
        }
    }

    public void DressRoom()
    {
        
    }

    public void Lockdown()
    {
        foreach (var door in doors)
        {
            door.LockDoor();
        }
    }

    public void ReleaseLockdown()
    {
        foreach (var door in doors)
        {
            door.UnlockDoor();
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
