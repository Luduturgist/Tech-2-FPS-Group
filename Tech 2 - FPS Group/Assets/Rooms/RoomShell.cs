using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using UnityEngine;

public class RoomShell : MonoBehaviour
{
    [NonSerialized] public Vector2Int gridPos;

    [NonSerialized] public Dictionary<Direction, Interact_Door> Doors = new Dictionary<Direction, Interact_Door>();

    public Room contents;
    public static RoomShell CurrentRoom;

    public void ShellInit()
    {
        contents.doors = Doors.Values.ToArray();
        contents.RoomInit();
    }

    public void RoomOpenTrigger()
    {
        contents.OpenRoom();
    }
}
