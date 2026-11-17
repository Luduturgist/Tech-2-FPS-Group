using UnityEngine;

public class Detector_SurpriseBox : SteamDetector
{
    [Space]

    [Header("Box Settings")]
    [SerializeField] GameObject spawnPrefab;
    [SerializeField] Transform spawnPoint;
    [SerializeField] bool triggerOnDetected = false;
    [SerializeField] bool rotateTowardsPlayer = false;

    GameObject spawnedObject;

    protected override void SteamDetected(SteamContainer steam)
    {
        if (triggerOnDetected)
        {
            OpenBox(steam.transform);
        }
    }

    public void OpenBox(Transform source)
    {
        spawnedObject = Instantiate(spawnPrefab);
        spawnedObject.transform.position = spawnPoint.position;
        spawnedObject.transform.rotation = spawnPoint.rotation;
        spawnedObject.GetComponent<EnemyFollow>().SetTarget(source);
        if (rotateTowardsPlayer)
        {
            Vector3 lookPos = source.transform.position;
            lookPos.y = transform.position.y;
            spawnedObject.transform.LookAt(lookPos);
        }
    }
}
