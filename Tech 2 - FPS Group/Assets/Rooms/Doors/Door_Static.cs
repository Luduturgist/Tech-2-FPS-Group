using UnityEngine;

public class Door_Static : Interact_Door
{
    [SerializeField] RoomShell RoomA;
    [SerializeField] RoomShell RoomB;

    protected override void Start()
    {
        base.Start();

        roomA = RoomA;
        roomB = RoomB;

        DoorInit();
    }
}
