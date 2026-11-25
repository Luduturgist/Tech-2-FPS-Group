using UnityEngine;

public class Door_Static : Interact_Door
{
    [SerializeField] RoomShell RoomA;
    [SerializeField] RoomShell RoomB;

    private void Start()
    {
        roomA = RoomA;
        roomB = RoomB;

        DoorInit();
    }
}
