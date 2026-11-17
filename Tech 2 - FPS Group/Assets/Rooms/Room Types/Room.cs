using System.Collections;
using NUnit.Framework;
using UnityEngine;

public class Room : MonoBehaviour
{
    public enum RoomType
    {
        Safe,
        Normal,
        Hard
    }

    public enum CardinalDirection {North, East, South, West}

    [SerializeField] RoomType roomType;
    [SerializeField] Interact_Door[] doors;
    [SerializeField] bool arena = false;

    private void Start()
    {
       
    }

    public void OpenRoom()
    {
        if (arena)
        {
            CardinalDirection playerDir;
            Vector3 playerDiff = transform.position - PlayerMovement.Instance.transform.position;
            Vector2 diff = new Vector2(playerDiff.z, playerDiff.y);


            if (Mathf.Abs(diff.x) > Mathf.Abs(diff.y))
            {
                playerDir = diff.x > 0 ? CardinalDirection.North : CardinalDirection.South;
            }
            else
            {
                playerDir = diff.y > 0 ? CardinalDirection.East : CardinalDirection.West;
            }

            int dir = 0;

            switch (playerDir)
            {
                case CardinalDirection.East:
                dir = 1;
                    break;
                case CardinalDirection.South:
                dir = 2;
                    break;
                case CardinalDirection.West:
                dir = 3;
                    break;
            }

            dir *= 90;

            transform.eulerAngles = new Vector3(0, dir, 0);
        }
    }

    public void DressRoom()
    {
        if (roomType == RoomType.Safe || roomType == RoomType.Hard)
        {
            Lockdown();
        }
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
