using System;
using UnityEngine;
using UnityEngine.Events;

public abstract class Interactable : MonoBehaviour
{
    public UnityEvent triggered;
    public bool available = true;
    [SerializeField] bool destroyOnInteract;

    InteractCast focused;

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
}
