using System;
using System.Collections.Generic;
using UnityEngine;

public class RoomShell : MonoBehaviour
{
    [NonSerialized] public Vector2Int gridPos;

    [NonSerialized] public Dictionary<Direction, Interact_Door> Doors = new Dictionary<Direction, Interact_Door>();

    public Room contents;
}
