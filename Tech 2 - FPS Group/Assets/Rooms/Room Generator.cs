using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class RoomGenerator : MonoBehaviour
{
    private void Update()
    {
        //Debug.Log(PlayerMovement.Instance.transform.position + " " + spawn.transform.position);
    }

    [Header("Grid")]
    [SerializeField] Vector2Int gridSize = new Vector2Int(5, 5);

    [Header("Referneces")]
    [SerializeField] bool limitRoomTypes = true;
    [Tooltip("The first one will be the default when nothing else is there")] [SerializeField] SpawnWeights[] roomTypes;
    [SerializeField] GameObject[] arenaRooms;
    [SerializeField] GameObject shellPrefab;
    [SerializeField] Transform roomParent;
    [SerializeField] GameObject doorPrefab;
    [SerializeField] Transform doorParent;
    [SerializeField] GameObject startingRoom;
    [SerializeField] PlayerMovement player;

    RoomShell[,] gridMatrix;
    List<RoomShell> emptyRooms = new List<RoomShell>();
    RoomShell spawn;

    void Start()
    {
        ProcessGrid();
        PopulateRooms();
        GenerateDoors();
        InitializeRooms();

        //SpawnRoom(gri, 0);
        //SpawnRoom(new Vector2Int(0, 1), -1, arenaRooms[0]);
        //SpawnRoom(new Vector2Int(0, 0), 1);

        
    }

    void InitializeRooms()
    {
        foreach (RoomShell shell in gridMatrix)
        {
            shell.ShellInit();
        }
    }

    void ProcessGrid()
    {
        RoomShell[,] processingMatrix = new RoomShell[gridSize.x, gridSize.y];

        for (int x = 0; x < gridSize.x; x++)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                RoomShell newRoom = Instantiate(shellPrefab, roomParent).GetComponent<RoomShell>();
                processingMatrix[x, y] = newRoom;
                newRoom.transform.localPosition = new Vector3(x * 20, 0, y * 20);
                emptyRooms.Add(newRoom);
                //newRoom.gameObject.SetActive(false);
            }
        }

        gridMatrix = processingMatrix;
    }

    void PopulateRooms()
    {
        spawn = GetBlankRoom();
        SpawnRoom(spawn, -1, startingRoom);
        RoomShell.CurrentRoom = spawn;

        foreach (GameObject prefab in arenaRooms)
        {
            RoomShell shell = GetBlankRoom();
            //shell.gameObject.SetActive(false);
            SpawnRoom(shell, -1, prefab);
        }

        for (int remainingRooms = emptyRooms.Count; remainingRooms > 0; remainingRooms--)
        {
            int i = remainingRooms - 1;
            //emptyRooms[i].gameObject.SetActive(false);
            SpawnRoom(emptyRooms[i], SelectRandomRoomType());
        }
        
        Room_Spawn spawnRoom = spawn.contents.GetComponent<Room_Spawn>();
<<<<<<< Updated upstream
        if (player == null)
        {
            PlayerMovement.Instance.GetComponent<Rigidbody>().position = spawnRoom.playerSpawn.position;
        }
        else
        {
            player.GetComponent<Rigidbody>().position = spawnRoom.playerSpawn.position;
        }
=======
        PlayerMovement.Instance.rb.position = spawnRoom.playerSpawn.position;
        Debug.Log("Defining player pos");
>>>>>>> Stashed changes
        //Debug.Log(PlayerMovement.Instance.transform.position + " " + spawn.transform.position);
        PlayerMovement.Instance.transform.rotation = spawnRoom.playerSpawn.rotation;
        //Transform catpos = spawnRoom.RandomCatSpawn();
        //CatMovement.ResetCat(catpos.position, true);

        roomParent.GetComponent<TerrainParent>().BakeNavigation();
        foreach (RoomShell shell in gridMatrix)
        {
            shell.gameObject.SetActive(shell == spawn);
            //Debug.Log(shell.gameObject.activeInHierarchy);
        }
    }

    RoomShell GetBlankRoom(bool removeFromList = false)
    {
        int rand = Random.Range(0, emptyRooms.Count-1);

        if (removeFromList)
        {
            emptyRooms.RemoveAt(rand);
        }

        return emptyRooms[rand];
    }

    int SelectRandomRoomType()
    {
        int weighting = 0;
        foreach (SpawnWeights room in roomTypes)
        {
            if (room.maxInstances > 0 || !limitRoomTypes)
            {
                weighting += room.weight;
            }
            
        }
        int rand = Random.Range(1, weighting);

        int countingWeight = 0;
        for(int i = 0; i < roomTypes.Length; i++)
        {
            if (roomTypes[i].maxInstances > 0 || !limitRoomTypes)

            countingWeight += roomTypes[i].weight;
            if (countingWeight >= rand)
            {
                roomTypes[i].maxInstances -= 1;
                return i;
            }
        }

        return 0;
    }

    //void ProcessGrid()
    //{
    //    RoomShell[,] processingMatrix = new RoomShell[gridSize.x, gridSize.y];
    //    int rawGrid = 0;

    //    for (int w = 0; w < gridSize.x; w++)
    //    {
    //        for (int h = 0; h < gridSize.y; h++)
    //        {
    //            processingMatrix[w, h] = gridPositions[rawGrid++];
    //        }
    //    }

    //    gridMatrix = processingMatrix;
    //    roomFlags = new bool[gridSize.x, gridSize.y];
    //}

    static readonly Dictionary<Direction, Vector2Int> offsets = new Dictionary<Direction, Vector2Int>
    {
        { Direction.North, new Vector2Int(0, 1) },
        { Direction.East,  new Vector2Int(1, 0) },
        { Direction.South, new Vector2Int(0, -1) },
        { Direction.West,  new Vector2Int(-1, 0) },
    };

    static Direction Opposite(Direction d) => (Direction)(((int)d + 2) % 4);

    public void GenerateDoors()
    {
        List<Interact_Door> doors = new List<Interact_Door>();

        int width = gridMatrix.GetLength(0);
        int height = gridMatrix.GetLength(1);

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                RoomShell room = gridMatrix[x, y];
                room.gridPos = new Vector2Int(x, y);

                foreach (var kvp in offsets)
                {
                    Direction dir = kvp.Key;

                    // A neighbor may have already created this door
                    if (room.Doors.ContainsKey(dir)) continue;

                    Vector2Int n = new Vector2Int(x, y) + kvp.Value;
                    bool inBounds = n.x >= 0 && n.x < width && n.y >= 0 && n.y < height;

                    Interact_Door door = Instantiate(doorPrefab, doorParent).GetComponent<Interact_Door>();
                    door.transform.localPosition = new Vector3(x * 20 + offsets[dir].x * 10, 0, y * 20 + offsets[dir].y * 10);
                    if (dir == Direction.East || dir == Direction.West)
                    {
                        door.transform.localEulerAngles = new Vector3(0, 90, 0);
                    }
                    if (!doors.Contains(door)) doors.Add(door);


                    door.roomA = room;
                    room.Doors[dir] = door;
                    door.triggered.AddListener(room.RoomOpenTrigger);

                    if (inBounds)
                    {
                        RoomShell neighbor = gridMatrix[n.x, n.y];
                        door.roomB = neighbor;
                        neighbor.Doors[Opposite(dir)] = door;  // same door object, shared
                    }
                    // else: roomB stays null, so IsEdge == true
                }
            }

        foreach (Interact_Door door in doors)
        {
            door.DoorInit();
        }
    }

    public void SpawnRoom(RoomShell shell, int roomTypeIndex, GameObject roomType = null)
    {
        if (emptyRooms.Contains(shell))
        {
            emptyRooms.Remove(shell);
        }
        else
        {
            Debug.LogError("This shell is already in use.");
            return;
        }

        GameObject prefab = roomType;
        if (roomTypeIndex >= 0)
        {
            prefab = roomTypes[roomTypeIndex].prefab;
        }

        GameObject spawn = Instantiate(prefab, shell.transform);
        Room roomInstance = spawn.GetComponent<Room>();

        if (!roomInstance.TryGetComponent<Room_Elevator>(out Room_Elevator e))
        {
            int rot = Random.Range(0, 3) * 90;

            spawn.transform.eulerAngles = new Vector3(0, rot, 0);
        }
        shell.contents = roomInstance;
    }
}
