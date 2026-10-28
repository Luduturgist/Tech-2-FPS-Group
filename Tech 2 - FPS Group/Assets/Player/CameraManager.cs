using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance;
    [SerializeField] Transform target;
    [SerializeField] CinemachineCamera cam;
    
    private void Start()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);
    }

    public void AssignCamera(Transform newParent)
    {
        cam.Follow = newParent;
    }
}
