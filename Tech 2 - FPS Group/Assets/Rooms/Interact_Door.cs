using UnityEngine;

public class Interact_Door : Interactable
{
    [SerializeField] public bool locked = false;

    public void UnlockDoor()
    {
        locked = false;
        available = true;
    }

    protected override void ProcessInteraction()
    {
        if (!locked)
        {
            OpenDoor();
        }
    }

    public void OpenDoor()
    {
        gameObject.SetActive(false);
    }

    public void CloseDoor()
    {
        gameObject.SetActive(true);
    }
}
