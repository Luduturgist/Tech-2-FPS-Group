using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance;
    [SerializeField] Transform target;
    [SerializeField] CinemachineCamera CMCam;
    [SerializeField] Camera cam;
    
    private void Start()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);
    }

    public void AssignCamera(Transform newParent)
    {
        CMCam.Follow = newParent;
    }

    public static Vector3 GetScreenPos(Vector3 worldPosition)
    {
        return Instance.cam.WorldToScreenPoint(worldPosition);
    }
}
