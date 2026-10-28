using System;
using UnityEngine;

public class PlayerMovement : Movement
{
    [Header("Reference")]
    public InputReader reader;

    [Header("Stats")]
    [SerializeField] Vector2 mouseSensitivity = new Vector2(1, 1);
    [SerializeField] Vector2 controllerSensitivity = new Vector2(150, 150);
    [SerializeField] float maxY = 85f;
    [SerializeField] float minY = -85f;
    [SerializeField] Transform headPivot;

    Vector2 lookStash = Vector2.zero;
    Vector2 controllerLook = Vector2.zero;
    [SerializeField] Transform yawPivot;   // new: the Yaw child; headPivot lives under it
    float yaw, pitch;

    //public Vector2 currentLookRot { get { return new Vector2(headPivot.rotation.z, bodyPivot.localEulerAngles.y); } }

    private void OnEnable()
    {
        reader.MoveEvent += MoveInput;
        reader.LookEvent += LookInput;
        reader.PauseEvent += FreeController;
        reader.FireEvent += FocusMouse;
    }

    private void OnDisable()
    {
        reader.MoveEvent -= MoveInput;
        reader.LookEvent -= LookInput;
        reader.PauseEvent -= FreeController;
        reader.FireEvent -= FocusMouse;
    }

    private void Start()
    {
        bodyPivot = yawPivot;              // Movement reads move direction from this (was `transform`)
        yaw = yawPivot.localEulerAngles.y;
        pitch = Mathf.DeltaAngle(0f, headPivot.localEulerAngles.x);
        CameraManager.Instance.AssignCamera(headPivot);
        //Application.targetFrameRate = 60;
    }

    public void FocusMouse()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void FreeController(bool value)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void FixedUpdate()
    {
        UpdateMovement(Time.fixedDeltaTime);
    }

    private void Update()
    {
        UpdateLook();
    }

    private void MoveInput(Vector2 input, bool controller)
    {
        direction = input;
        //if (controller) Debug.Log(input);
    }

    private void LookInput(Vector2 input, bool controller)
    {
        if (!controller)
        {
            lookStash = input;
            controllerLook = Vector2.zero;
        }
        else
        {
            lookStash = Vector2.zero;
            controllerLook = input;
        }
        //if (onInput) UpdateLook();
    }

    private void UpdateLook()
    {
        if (lookStash != Vector2.zero)
        {
            ProcessLook(lookStash, mouseSensitivity);
            //print("mouse " + lookStash);
            lookStash = Vector2.zero;
        }
        else if (controllerLook != Vector2.zero)
        {
            ProcessLook(controllerLook * Time.deltaTime, controllerSensitivity);
        }
    }

    private void ProcessLook(Vector2 change, Vector2 modifier)
    {
        yaw += change.x * modifier.x;
        pitch = Mathf.Clamp(pitch - change.y * modifier.y, minY, maxY);

        yawPivot.localRotation = Quaternion.Euler(0f, yaw, 0f);
        headPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        //bodyPivot.localEulerAngles += new Vector3(0, change.x * modifier.x, 0);

        //Vector3 last = headPivot.localEulerAngles;
        //headPivot.localEulerAngles -= new Vector3(change.y * modifier.y, 0, 0);

        //if (headPivot.localEulerAngles.x > maxY && headPivot.localEulerAngles.x < 180)
        //{
        //    headPivot.localEulerAngles = new Vector3(maxY, 0, 0);
        //}
        //else if (headPivot.localEulerAngles.x < 360 + minY && headPivot.localEulerAngles.x > 180)
        //{
        //    headPivot.localEulerAngles = (new Vector3(360 + minY, 0, 0));
        //}
    }

    public void LockMouse(CursorLockMode value)
    {
        Cursor.lockState = value;
    }
}
