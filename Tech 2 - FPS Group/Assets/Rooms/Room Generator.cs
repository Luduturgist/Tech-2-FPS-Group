using UnityEngine;


public class RoomGenerator : MonoBehaviour
{
    [System.Serializable]
    public struct RoomWeights
    {
        public GameObject room;
        public float weight;
    }


    [Header("Grid")]
    [SerializeField] Vector2Int gridSize = new Vector2Int(5, 5);
    [SerializeField] RoomShell[] gridPositions;

    [Header("Room Types")]
    [SerializeField] RoomWeights[] randomRoom;
    [SerializeField] GameObject[] arenaRooms;

    RoomShell[,] gridMatrix;
    bool[,] roomFlags;

    void Start()
    {
        ProcessGrid();
        SpawnRoom(gridMatrix[1, 1], 0);
        SpawnRoom(gridMatrix[0, 1], -1, arenaRooms[0]);
        SpawnRoom(gridMatrix[0, 0], 1);
    }

    void ProcessGrid()
    {
        RoomShell[,] processingMatrix = new RoomShell[gridSize.x, gridSize.y];
        int rawGrid = 0;

        for (int w = 0; w < gridSize.x; w++)
        {
            for (int h = 0; h < gridSize.y; h++)
            {
                processingMatrix[w, h] = gridPositions[rawGrid++];
            }
        }

        gridMatrix = processingMatrix;
        roomFlags = new bool[gridSize.x, gridSize.y];
    }

    public void GenerateRooms()
    {
        for (int w = 0; w < gridSize.x; w++)
        {
            for (int h = 0; h < gridSize.y; h++)
            {
                if (!roomFlags[w, h])
                {
                    SpawnRoom(gridMatrix[w, h], 0);
                    roomFlags[w, h] = false;
                }
            }
        }
    }

    public void SpawnRoom(RoomShell shell, int roomIndex, GameObject roomType = null)
    {
        GameObject prefab = roomType;
        if (roomIndex >= 0)
        {
            prefab = randomRoom[roomIndex].room;
        }

        GameObject spawn = Instantiate(prefab, shell.transform);
        Room roomInstance = spawn.GetComponent<Room>();

        int rot = Random.Range(0, 3) * 90;
        
        spawn.transform.eulerAngles = new Vector3(0, rot, 0);
    }
}
