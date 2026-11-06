using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UIElements;
using static PlayerInput;

[CreateAssetMenu(fileName = "InputReader", menuName = "Scriptable Objects/InputReader")]
public class InputReader : ScriptableObject, IPlayerActions
{
    
    public event Action<Vector2, bool> MoveEvent;
    public event Action<Vector2, bool> LookEvent;
    public event Action JumpEvent;
    public event Action<bool> InteractEvent;
    public event Action<bool> SprintEvent;
    public event Action<bool> PauseEvent;
    public event Action<bool> FireEvent;


    public bool controller = false;
    InputDevice lastDevice;
    PlayerInput input;  
    Vector2 controllerInput;

    public void OnLook(InputAction.CallbackContext context)
    {
        //CheckForController(context.control.device);
        LookEvent?.Invoke(context.ReadValue<Vector2>(), false);
        //Debug.Log("raw mouse " + context.ReadValue<Vector2>());
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        //CheckForController(context.control.device);
        MoveEvent?.Invoke(context.ReadValue<Vector2>(), false);
    }

    public void OnControllerHorizontal(InputAction.CallbackContext context)
    {
        controller = true;
        controllerInput.x = context.ReadValue<float>();
        LookEvent?.Invoke(controllerInput, true);
    }

    public void OnControllerVertical(InputAction.CallbackContext context)
    {
        controller = true;
        controllerInput.y = context.ReadValue<float>();
        LookEvent?.Invoke(controllerInput, true);
    }

    public void OnControllerMove(InputAction.CallbackContext context)
    {
        MoveEvent?.Invoke(context.ReadValue<Vector2>(), true);
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            FireEvent?.Invoke(true);
        }
        else if (context.canceled)
        {
            FireEvent?.Invoke(false);
        }
        
    }

    private void OnEnable()
    {
        if (input == null)
        {
            input = new PlayerInput();
            input.Player.SetCallbacks(this);
        }
        input.Player.Enable();
    }

    private void OnDisable() {
        input.Player.Disable();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if(context.performed) InteractEvent?.Invoke(true);
        else if (context.canceled) InteractEvent?.Invoke(false);
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if(context.performed) PauseEvent?.Invoke(true);
        else if(context.canceled) PauseEvent?.Invoke(false);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            JumpEvent?.Invoke();
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        SprintEvent?.Invoke(context.performed);
    }
}