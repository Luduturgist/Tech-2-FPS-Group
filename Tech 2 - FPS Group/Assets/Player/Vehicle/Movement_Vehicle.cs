using UnityEngine;

public class Movement_Vehicle : Movement
{
    public InputReader reader;
    [SerializeField] Transform rootPivot;
    [SerializeField] Transform headPivot;
    [SerializeField] Transform playerSpawn;
    [SerializeField] Vector2 mouseSensitivity = new Vector2(1, 1);
    [SerializeField] Vector2 controllerSensitivity = new Vector2(150, 150);
    [SerializeField] float rotationSpeed = 1;
    [SerializeField] float maxY = 85f;
    [SerializeField] float minY = -85f;


    bool driving = false;
    Vector2 lookStash = Vector2.zero;
    Vector2 controllerLook = Vector2.zero;
    float yaw, pitch;
    PlayerMovement playerBody;
    float rotation = 0;


    private void OnEnable()
    {
        reader.MoveEvent += MoveInput;
        reader.LookEvent += LookInput;
        //reader.PauseEvent += FreeController;
        //reader.FireEvent += FocusMouse;
        //reader.InteractEvent += TryLeaveVehicle;
        reader.JumpEvent += TryLeaveVehicle;
    }

    private void OnDisable()
    {
        reader.MoveEvent -= MoveInput;
        reader.LookEvent -= LookInput;
        //reader.PauseEvent -= FreeController;
        //reader.FireEvent -= FocusMouse;
        //reader.InteractEvent -= TryLeaveVehicle;
        reader.JumpEvent += TryLeaveVehicle;
    }

    void Start()
    {
        bodyPivot = transform;
    }

    private void MoveInput(Vector2 input, bool controller)
    {
        if(driving)
        {
            direction.y = input.y;
            rotation = input.x;
        }
        //if (controller) Debug.Log(input);
    }


    private void Update()
    {
        if (driving)
        {
            UpdateLook();
        }
    }

    void FixedUpdate()
    {
        if (driving)
        {
            UpdateMovement(Time.fixedDeltaTime);
        }
    }

    protected override void UpdateMovement(float delta, float mult = 1)
    {
        base.UpdateMovement(delta, mult);
        if(rotation != 0)
        {
            transform.eulerAngles += new Vector3(0, delta * rotation * rotationSpeed, 0);
        }
    }

    public void EnterVehicle(PlayerMovement body)
    {
        rb.isKinematic = false;
        playerBody = body;
        body.gameObject.SetActive(false);
        body.GetComponent<InteractCast>().Unfocus();
        driving = true;
        if (PlayerCat.PlayerHeldCat.holdingCat)
        {
            PlayerCat.PlayerHeldCat.DropCat();
        }
        CameraManager.Instance.AssignCamera(headPivot);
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

        rootPivot.localRotation = Quaternion.Euler(0f, yaw, 0f);
        headPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void LookInput(Vector2 input, bool controller)
    {
        if(!driving) return;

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

    public void TryLeaveVehicle()
    {
        LeaveVehicle();
    }

    void LeaveVehicle()
    {
        if(driving)
        {
            CameraManager.Instance.AssignCamera(playerBody.headPivot);
            driving = false;
            playerBody.transform.position = playerSpawn.position;
            playerBody.transform.rotation = playerSpawn.rotation;
            playerBody.gameObject.SetActive(true);
            rb.isKinematic = true;
        }
    }



}
