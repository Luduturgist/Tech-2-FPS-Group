using NUnit.Framework;
using UnityEngine;

public class Room_Spawn : Room
{
    public Transform[] catSpawn;
    public Transform playerSpawn;

    public Transform RandomCatSpawn()
    {
        int rand = Random.Range(0, catSpawn.Length - 1);
        return catSpawn[rand];
    }

    public override void RoomInit()
    {
        base.RoomInit();
        foreach(Interact_Door door in doors)
        {
            door.LockDoor();
        }
    }

    public void UnlockRoom()
    {
        foreach(Interact_Door door in doors)
        {
            door.LockDoor(false);
        }
    }
}
