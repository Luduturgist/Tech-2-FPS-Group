using System;
using UnityEngine;
using UnityEngine.Events;

public abstract class Interactable : MonoBehaviour
{
    [Header("Interactable")]
    public bool available = true;
    [SerializeField] bool destroyOnInteract;
    public UnityEvent triggered;


    protected InteractCast focused;

    public void Interact()
    {
        if (available)
        {
            triggered?.Invoke();
            ProcessInteraction();

            if (destroyOnInteract)
            {
                focused.Unfocus();
                Destroy(gameObject);
            }
        }
    }

    protected abstract void ProcessInteraction();

    public void Focus(InteractCast casting)
    {
        focused = casting;
    }

    public void Unfocus()
    {
        if (focused == null)
        {
            return;
        }

        focused.Unfocus();
        focused = null;
    }

    public void DisableInteractable()
    {
        available = false;
    }
}
