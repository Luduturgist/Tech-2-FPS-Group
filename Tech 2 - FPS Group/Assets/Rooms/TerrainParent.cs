using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class TerrainParent : MonoBehaviour
{
    [SerializeField] NavMeshSurface debugMesh;
    [SerializeField] NavMeshSurface catMesh;
    [SerializeField] NavMeshSurface arMesh;

    public void BakeNavigation()
    {
        debugMesh.BuildNavMesh();
        catMesh.BuildNavMesh();
        arMesh.BuildNavMesh();
    }
}
