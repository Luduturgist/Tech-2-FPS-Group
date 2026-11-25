using UnityEditor.SceneManagement;
using UnityEngine;
using static Unity.VisualScripting.Member;

public class Interact_Box : Interactable
{
    [Header("Box Settings")]

    [SerializeField] GameObject spawnPrefab;
    public Transform spawnPoint;
    [SerializeField] SteamDetector detection;
    [SerializeField] float benignAutoTriggerChange = 0.2f;
    [SerializeField] GameObject boxLidClosed;
    [SerializeField] GameObject boxLidOpen;
    public Interact_CatDen catDen;
    [SerializeField] GameObject emptyIndicator;
    [SerializeField] GameObject fullIndicator;

    bool triggerOnDetection = false;

    GameObject spawnedObject;
    bool opened = false;

    private void Awake()
    {
        detection.Detected += SteamDetected;
        catDen.RecievedCat += CatGet;
        //DefineBoxContents(spawnPrefab);
    }

    void CatGet()
    {
        emptyIndicator.SetActive(false);
        fullIndicator.SetActive(true);
        available = true;
    }

    public void DefineBoxContents(GameObject prefab)
    {
        if (prefab.TryGetComponent<CatMovement> (out CatMovement c))
        {
            CatSpawn();
            return;
        }

        spawnPrefab = prefab;

        bool auto = prefab.TryGetComponent<EnemyFollow>(out EnemyFollow e);
        float rand = Random.Range(0f, 1f);
        auto = auto || rand <= benignAutoTriggerChange;
        triggerOnDetection = auto;
        emptyIndicator.SetActive(prefab == null);
        fullIndicator.SetActive(prefab != null);
        available = prefab != null;
    }

    void CatSpawn()
    {
        opened = true;
        boxLidClosed.SetActive(false);
        boxLidOpen.SetActive(true);
        catDen.StashCat();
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
            emptyIndicator.SetActive(true);
            fullIndicator.SetActive(false);
            opened = false;
        }
    }

    public void OpenBox(SteamContainer source)
    {
        emptyIndicator.SetActive(true);
        fullIndicator.SetActive(false);
        opened = true;
        spawnedObject = Instantiate(spawnPrefab, spawnPoint.position, spawnPoint.rotation);
        boxLidClosed.SetActive(false);
        boxLidOpen.SetActive(true);
        catDen.denIsOpen = true;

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
