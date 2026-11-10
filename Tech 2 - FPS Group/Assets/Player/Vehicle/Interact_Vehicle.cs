using UnityEngine;

public class Interact_Vehicle : Interactable
{
    Movement_Vehicle movement;

    void Start()
    {
        movement = GetComponent<Movement_Vehicle>();
    }

    protected override void ProcessInteraction()
    {
        movement.EnterVehicle(PlayerMovement.Instance);
    }
}
