using UnityEngine;

public class Detector_SurpriseBox : SteamDetector
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform spawnPoint;

    GameObject spawnedEnemy;

    protected override void Arise(SteamContainer steam)
    {
        spawnedEnemy = Instantiate(enemyPrefab);
        spawnedEnemy.transform.position = spawnPoint.position;
        spawnedEnemy.transform.rotation = spawnPoint.rotation;
        spawnedEnemy.GetComponent<EnemyFollow>().SetTarget(steam.transform);
        Vector3 lookPos = steam.transform.position;
        lookPos.y = transform.position.y;
        spawnedEnemy.transform.LookAt(lookPos);
    }
}
