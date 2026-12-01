using UnityEngine;

public class Room_Elevator : Room
{
    [Header("Elevator")]
    [SerializeField] Transform elevator;
    [SerializeField] Transform elevatorTopHeight;
    [SerializeField] GameObject elevatorCage;
    [SerializeField] float elevatorSpeed = 1;
    [SerializeField] Light sunlight;
    [SerializeField] Color topsideSky;
    [SerializeField] Color topsideEquator;
    [SerializeField] Color topsideGround;
    [SerializeField] EnemyFollow[] topsideEnemies;

    float speed;
    float startingIntensity;
    float startingY;
    Color startingGround;
    Color startingEquator;
    Color startingSky;

    private void Start()
    {
        startingIntensity = sunlight.intensity;
        sunlight.intensity = 0;
        startingY = elevator.transform.position.y;
        startingGround = RenderSettings.ambientGroundColor;
        startingEquator = RenderSettings.ambientEquatorColor;
        startingSky = RenderSettings.ambientSkyColor;
        foreach (EnemyFollow enemy in topsideEnemies)
        {
            enemy.gameObject.SetActive(false);
        }
    }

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
                sunlight.intensity = startingIntensity;
                ActivateTopside();
            }
            elevator.position = pos;
            float progress = (elevator.position.y - startingY) / (elevatorTopHeight.position.y - startingY);
            sunlight.intensity = startingIntensity * progress;
            RenderSettings.ambientGroundColor = Color.Lerp(startingGround, topsideGround, progress);
            RenderSettings.ambientEquatorColor = Color.Lerp(startingEquator, topsideEquator, progress);
            RenderSettings.ambientSkyColor = Color.Lerp(startingSky, topsideSky, progress);
        }
    }

    void ActivateTopside()
    {
        foreach (EnemyFollow enemy in topsideEnemies)
        {
            enemy.gameObject.gameObject.SetActive(true);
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
