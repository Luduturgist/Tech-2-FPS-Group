using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerMovement : Movement
{
    [Header("Reference")]
    public InputReader reader;
    [SerializeField] public Transform rootPivot;   // new: the Yaw child; headPivot lives under it
    [SerializeField] public Transform headPivot;
    [SerializeField] SteamContainer steam;
    [SerializeField] Image blackScreen;

    [Space]

    [Header("Stats")]
    [SerializeField] Vector2 mouseSensitivity = new Vector2(1, 1);
    [SerializeField] Vector2 controllerSensitivity = new Vector2(150, 150);
    [SerializeField] float maxY = 85f;
    [SerializeField] float minY = -85f;
    [SerializeField] float jumpStrength = 10;
    [SerializeField] float airMultiplier = 0.4f;
    //[SerializeField] float gravity = 1;
    [SerializeField] LayerMask ground;
    [SerializeField] float minSprintMultiplier = 1.3f;
    [SerializeField] float maxSprintMultiplier = 1.3f;
    [SerializeField] float sprintSteamThreshold = 2;
    [SerializeField] float deathFloor = -40;
    // [SerializeField] float sprintLookModifier = 0.6f;
    // [SerializeField] float sprintSteamDrain = 0.2f;

    Vector2 lookStash = Vector2.zero;
    Vector2 controllerLook = Vector2.zero;
    float yaw, pitch;
    public static PlayerMovement Instance;
    bool grounded = true;
    bool sprinting = false;
    [NonSerialized] public Dictionary<string, float> lookMultipliers = new Dictionary<string, float>();
    [NonSerialized] public float steamSprintMultiplier = 1;
    const string SprintMult = "SprintMult";
    public static int lastScene;

    //public Vector2 currentLookRot { get { return new Vector2(headPivot.rotation.z, bodyPivot.localEulerAngles.y); } }

    private void OnEnable()
    {
        reader.MoveEvent += MoveInput;
        reader.LookEvent += LookInput;
        reader.PauseEvent += FreeController;
        reader.FireEvent += FocusMouse;
        reader.JumpEvent += PlayerJump;
        reader.SprintEvent += PlayerSprint;
        //steam.Depleted += Die;
        direction = Vector2.zero;
    }

    private void OnDisable()
    {
        reader.LookEvent -= LookInput;
        reader.MoveEvent -= MoveInput;
        reader.PauseEvent -= FreeController;
        reader.FireEvent -= FocusMouse;
        reader.JumpEvent -= PlayerJump;
        reader.SprintEvent -= PlayerSprint;
        //steam.Depleted -= Die;
        direction = Vector2.zero;
    }

    private void Start()
    {
        Instance = this;
        lastScene = SceneManager.GetActiveScene().buildIndex;
        Debug.Log("Player Singleton");

        bodyPivot = rootPivot;              // Movement reads move direction from this (was `transform`)
        yaw = rootPivot.localEulerAngles.y;
        pitch = Mathf.DeltaAngle(0f, headPivot.localEulerAngles.x);
        CameraManager.Instance.AssignCamera(headPivot);
        //Application.targetFrameRate = 60;
    }

    private void FixedUpdate()
    {
        if (!CheckGrounded())
        {
            ;
        }

        UpdateMovement(Time.fixedDeltaTime);

        if (transform.position.y <= deathFloor)
        {
            Die();
        }
    }

    protected override void UpdateMovement(float delta, float speedMult = 1, float accelMult = 1)
    {
        if (!CheckGrounded())
        {
            accelMult *= airMultiplier;
        }

        // if (sprinting && direction.y >= 0)
        // {
        //     if (steam.steamAmount >= sprintSteamThreshold)
        //     {
        //         speedMult = Mathf.Lerp(minSprintMultiplier, maxSprintMultiplier, steamSprintMultiplier);
        //     }
        //     else
        //     {
        //         sprinting = false;
        //     }
        //     steam.DrainSteam(Time.deltaTime * sprintSteamDrain);
        // }


        if (steam.steamAmount >= sprintSteamThreshold)
        {
            if (sprinting)
            {
                speedMult = 1;
            }
            else
            {
                float sprintMult = Mathf.Lerp(minSprintMultiplier, maxSprintMultiplier, steamSprintMultiplier);
                speedMult *= sprintMult;
                accelMult *= sprintMult;
            }
        }

        // else
        // {
        //     lookMultipliers[SprintMult] = 1;
        // }

        base.UpdateMovement(Time.fixedDeltaTime, speedMult, accelMult);
    }

    private void Update()
    {
        UpdateLook();
    }
    public void Die()
    {
        blackScreen.gameObject.SetActive(true);
        SceneManager.LoadScene("Death Scene");
    }

    private void OnTriggerEnter(Collider other)
    {
        grounded = true;
    }

    private void OnTriggerExit(Collider other)
    {
        grounded = false;
    }

    public void PlayerSprint(bool value)
    {
        sprinting = value;

        // if (steam.steamAmount >= sprintSteamThreshold)
        // {
        //     if (value && direction.y >= 0)
        //     {
        //         lookMultipliers[SprintMult] = sprintLookModifier;
        //     }
        //     else
        //     {
        //         lookMultipliers[SprintMult] = 1;
        //     }
        // }
        
    }

    public void PlayerJump()
    {
        if (CheckGrounded())
        {
            rb.linearVelocity += new Vector3(0, jumpStrength, 0);
        }
    }

    public void FocusMouse(bool value)
    {
        if (value)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void FreeController(bool value)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private bool CheckGrounded()
    {
        bool castHit = Physics.Raycast(transform.position + new Vector3(0, 0.5f, 0), Vector3.down, 0.55f);

        return castHit || grounded;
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
        float mult = 1;

        foreach(float m in lookMultipliers.Values)
        {
            mult *= m;
        }

        if (lookStash != Vector2.zero)
        {
            ProcessLook(lookStash, mouseSensitivity * mult);
            //print("mouse " + lookStash);
            lookStash = Vector2.zero;
        }
        else if (controllerLook != Vector2.zero)
        {
            ProcessLook(controllerLook * Time.deltaTime, controllerSensitivity * mult);
        }
    }

    private void ProcessLook(Vector2 change, Vector2 modifier)
    {
        yaw += change.x * modifier.x;
        pitch = Mathf.Clamp(pitch - change.y * modifier.y, minY, maxY);

        rootPivot.localRotation = Quaternion.Euler(0f, yaw, 0f);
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
