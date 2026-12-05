using UnityEngine.SceneManagement;
using UnityEngine;
using static Unity.VisualScripting.Member;
using System.Xml.Serialization;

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
        //emptyIndicator.SetActive(false);
        //fullIndicator.SetActive(true);
        available = true;
    }

    public void DefineBoxContents(GameObject prefab)
    {
        if (prefab.TryGetComponent<CatMovement> (out CatMovement c))
        {
            CatSpawn();
            interactionText = "Pick up cat";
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
                OpenBox(Steam_Player.PlayerSteam);
            }
        }
        else if (catDen.hidingCat)
        {
            showDisabledText = false;
            catDen.TakeCat();
            available = false;
            boxLidClosed.SetActive(true);
            boxLidOpen.SetActive(false);
            emptyIndicator.SetActive(true);
            fullIndicator.SetActive(false);
            opened = false;
        }
        else if (PlayerCat.PlayerHeldCat.holdingCat)
        {
            PlayerCat.CatPickedUp -= PickupUpdate;
            PlayerCat.CatDropped -= PickupUpdate;
            catDen.StashCat();
            PlayerCat.PlayerHeldCat.DropCat(false);
            showDisabledText = false;
            interactionText = "Pick up cat";
            available = true;
        }
    }

    public void OpenBox(SteamContainer source)
    {
        showDisabledText = true;
        interactionText = "Hide cat";
        emptyIndicator.SetActive(true);
        fullIndicator.SetActive(false);
        opened = true;
        spawnedObject = Instantiate(spawnPrefab, spawnPoint.position, spawnPoint.rotation);
        boxLidClosed.SetActive(false);
        boxLidOpen.SetActive(true);
        catDen.denIsOpen = true;
        disabledText = "Not Holding Cat";

        EnemyFollow enemy;
        if (spawnedObject.TryGetComponent<EnemyFollow>(out enemy))
        {
            enemy.SetTarget(source.GetComponent<CombatTarget>());
            Vector3 lookPos = source.transform.position;
            lookPos.y = transform.position.y;
            spawnedObject.transform.LookAt(lookPos);
        }

        PlayerCat.CatPickedUp += PickupUpdate;
        PlayerCat.CatDropped += PickupUpdate;
        PickupUpdate();
    }

    void PickupUpdate()
    {
        available = PlayerCat.PlayerHeldCat.holdingCat;
    }
}
