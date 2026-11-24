using UnityEngine;
using static Unity.VisualScripting.Member;

public class Interact_Box : Interactable
{
    [Header("Box Settings")]

    [SerializeField] GameObject spawnPrefab;
    [SerializeField] Transform spawnPoint;
    [SerializeField] SteamDetector detection;
    [SerializeField] float benignAutoTriggerChange = 0.2f;
    [SerializeField] GameObject boxLidClosed;
    [SerializeField] GameObject boxLidOpen;
    [SerializeField] Interact_CatDen catDen;
    [SerializeField] GameObject emptyIndicator;
    [SerializeField] GameObject fullIndicator;

    bool triggerOnDetection = false;

    GameObject spawnedObject;
    bool opened = false;

    private void Start()
    {
        detection.Detected += SteamDetected;
        DefineBoxContents(spawnPrefab);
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
        float rand = Random.Range(0f, 1f);
        auto = auto || rand <= benignAutoTriggerChange;
        triggerOnDetection = auto;
        emptyIndicator.SetActive(prefab == null);
        fullIndicator.SetActive(prefab != null);
        available = prefab != null;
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
            boxLidClosed.SetActive(true);
            boxLidOpen.SetActive(false);
        }
    }

    public void OpenBox(SteamContainer source)
    {
        emptyIndicator.SetActive(true);
        fullIndicator.SetActive(false);
        spawnedObject = Instantiate(spawnPrefab);
        spawnedObject.transform.position = spawnPoint.position;
        spawnedObject.transform.rotation = spawnPoint.rotation;
        opened = true;
        boxLidClosed.SetActive(false);
        boxLidOpen.SetActive(true);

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
