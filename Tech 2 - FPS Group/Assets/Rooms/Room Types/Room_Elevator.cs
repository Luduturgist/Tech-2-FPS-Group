using UnityEngine;

public class Room_Elevator : Room
{
    [SerializeField] Transform elevator;
    [SerializeField] Transform elevatorTopHeight;
    [SerializeField] GameObject elevatorCage;
    [SerializeField] float elevatorSpeed = 1;

    float speed;

    private void Update()
    {
        if (speed > 0)
        {
            Vector3 pos = elevator.position + (Vector3.up * speed * Time.deltaTime);
            if (pos.y >= elevatorTopHeight.position.y)
            {
                pos.y = elevatorTopHeight.position.y;
                speed = 0;
                elevatorCage.SetActive(false);
            }
            elevator.position = pos;
        }
    }

    public override void RoomInit()
    {
        
    }

    public void StartElevator()
    {
        speed = elevatorSpeed;
        elevatorCage.SetActive(true);
    }
}
