using UnityEngine;
using UnityEngine.UI;

public class CastUI : MonoBehaviour
{
    [Header("Places")]
    [SerializeField] Sprite focused;
    [SerializeField] Sprite unfocused;

    [Header("Settings")]
    [SerializeField] float maxDistance = 100;
    [SerializeField] LayerMask mask;

    [Header("References")]
    [SerializeField] Image followUI;
    [SerializeField] Transform raycastSource;

    Vector3 startingPos;

    private void Start()
    {
        startingPos = followUI.transform.position;
    }

    private void LateUpdate()
    {
        RaycastHit hit;

        if (!Physics.Raycast(raycastSource.position, raycastSource.forward, out hit, maxDistance, mask))
        {
            followUI.sprite = unfocused;
            //print("unfocused");
            followUI.transform.position = startingPos;
            return;
        }
        //print("focused");
        followUI.sprite = focused;

        Vector3 screenPos = Camera.main.WorldToScreenPoint(hit.point);
        followUI.transform.position = screenPos;
    }
}
