using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SearchService;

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
    [SerializeField] bool arena = false;
    public CatDen vent;
    
    bool sealBroken = false;
    public static Room CurrentRoom;

    public void OpenRoom()
    {
        if (sealBroken) return;

        sealBroken = true;


        if (arena)
        {
            Direction playerDir;
            Vector3 playerDiff = transform.position - PlayerMovement.Instance.transform.position;
            Vector2 diff = new Vector2(playerDiff.x, playerDiff.z);


            if (Mathf.Abs(diff.x) > Mathf.Abs(diff.y))
            {
                playerDir = diff.x > 0 ? Direction.East : Direction.West;
            }
            else
            {
                playerDir = diff.y > 0 ? Direction.South : Direction.North;
            }

            int dir = 0;

            switch (playerDir)
            {
                case Direction.East:
                dir = 1;
                    break;
                case Direction.South:
                dir = 2;
                    break;
                case Direction.West:
                dir = 3;
                    break;
            }

            dir *= -90;

            transform.eulerAngles = new Vector3(0, dir, 0);
            Debug.Log("Player came from " + playerDir);
        }

    }

    public void ReleaseLockdown()
    {
        foreach (var door in doors)
        {
            door.LockDoor(false);
        }
    }
}
