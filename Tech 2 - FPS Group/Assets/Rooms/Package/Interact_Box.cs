using UnityEngine;

public class Interact_Box : Interactable
{
    [SerializeField] Detector_SurpriseBox box;

    protected override void ProcessInteraction()
    {
        box.OpenBox(PlayerMovement.Instance.transform);
        available = false;
    }
}
