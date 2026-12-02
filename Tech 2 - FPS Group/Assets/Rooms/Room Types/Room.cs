using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SearchService;

public class Room : MonoBehaviour
{
    //public enum RoomType
    //{
    //    Safe,
    //    Normal,
    //    Hard
    //}

    [Header("Room")]
    //[SerializeField] RoomType roomType;
    [NonSerialized] public Interact_Door[] doors;
    [SerializeField] bool arena = false;
    [SerializeField] Interact_Box[] boxes;
    [SerializeField] SpawnWeights[] boxContents;
    public Interact_CatDen vent;
    
    bool sealBroken = false;
    //public static Room CurrentRoom;

    public virtual void RoomInit()
    {
        RandomizeBoxes();
    }

    public Interact_CatDen FindClosestDen(Vector3 start)
    {
        if (boxes.Length > 0)
        {
            Interact_CatDen closest = vent;
            float closestDistance = Vector3.Distance(start, vent.transform.position);
            if (boxes.Length > 0)
            {
                foreach (Interact_Box box in boxes)
                {
                    if (box.catDen.CanTakeCat && Vector3.Distance(start, box.spawnPoint.position) < closestDistance)
                    {
                        closest = box.catDen;
                    }
                }
            }
            

            return closest;
        }

        return vent;
    }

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
            //`Debug.Log("Player came from " + playerDir);
        }

    }

    public void LockDoors(bool locking = true)
    {
        foreach(Interact_Door door in doors)
        {
            door.LockDoor(locking);
        }
    }


    public void ReleaseLockdown()
    {
        foreach (var door in doors)
        {
            door.LockDoor(false);
        }
    }

    public void RandomizeBoxes()
    {
        if (boxContents.Length == 0 || boxes.Length == 0) return;

        Interact_Box[] randomBoxes = boxes;
        for (int i = boxes.Length - 1; i > 0; i--)
        {
            int randomIndex = UnityEngine.Random.Range(0, i + 1);

            (randomBoxes[i], randomBoxes[randomIndex]) = (randomBoxes[randomIndex], randomBoxes[i]);
        }

        for (int i = 0; i < boxes.Length; i++)
        {
            int range = 0;
            foreach (SpawnWeights weight in boxContents)
            {
                if (weight.maxInstances > 0)
                {
                    range += weight.weight;
                }
            }
            if (range == 0) return;

            int rand = UnityEngine.Random.Range(1, range);

            int count = 0;
            for (int w = 0; w < boxContents.Length; w++)
            {
                count += boxContents[w].weight;
                if (count >= rand && boxContents[w].maxInstances > 0)
                {
                    boxContents[w].maxInstances--;
                    boxes[i].DefineBoxContents(boxContents[w].prefab);
                    break;
                }
            }
        }
    }
}
