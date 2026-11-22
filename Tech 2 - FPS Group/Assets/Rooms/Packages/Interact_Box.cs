using UnityEngine;
using static Unity.VisualScripting.Member;

public class Interact_Box : Interactable
{
    [Header("Box Settings")]

    [SerializeField] GameObject spawnPrefab;
    [SerializeField] Transform spawnPoint;
    [SerializeField] SteamDetector detection;
    [SerializeField] Vector2 benignAutoTriggerChange = new Vector2(1, 10);
    [SerializeField] GameObject boxLidClosed;
    [SerializeField] GameObject boxLidOpen;
    [SerializeField] Interact_CatDen catDen;

    bool triggerOnDetection = false;

    GameObject spawnedObject;
    bool opened = false;

    private void Start()
    {
        detection.Detected += SteamDetected;
    }

    private void Update()
    {
        if (opened && !catDen.expended)
        {
            available = focused != null && (catDen.CanTakeCat && PlayerCat.PlayerHeldCat.holdingCat);
        }
    }

    public void DefineBoxContents(GameObject prefab)
    {
        spawnPrefab = prefab;

        bool auto = prefab.TryGetComponent<EnemyFollow>(out EnemyFollow e);
        float rand = Random.Range(0, benignAutoTriggerChange.y);
        auto = auto || rand >= benignAutoTriggerChange.x;
        triggerOnDetection = auto;
    }

    public void SteamDetected(SteamContainer container)
    {
        if (available && triggerOnDetection)
        {
            OpenBox(container);
        }
    }

    protected override void ProcessInteraction()
    {
        if (!opened)
        {
            if (spawnPrefab != null)
            {
                OpenBox(SteamContainer.PlayerSteam);
            }
        }
        else if (catDen.hidingCat)
        {
            catDen.TakeCat();
            available = false;
        }
    }

    public void OpenBox(SteamContainer source)
    {
        spawnedObject = Instantiate(spawnPrefab);
        spawnedObject.transform.position = spawnPoint.position;
        spawnedObject.transform.rotation = spawnPoint.rotation;

        EnemyFollow enemy;
        if (spawnedObject.TryGetComponent<EnemyFollow>(out enemy))
        {
            enemy.SetTarget(source.GetComponent<CombatTarget>());
            Vector3 lookPos = source.transform.position;
            lookPos.y = transform.position.y;
            spawnedObject.transform.LookAt(lookPos);
        }
    }
}
