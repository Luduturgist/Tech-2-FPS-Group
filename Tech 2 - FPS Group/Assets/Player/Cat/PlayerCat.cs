using Unity.VisualScripting;
using UnityEngine;

public class PlayerCat : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] bool startHeld;
    [SerializeField] float healInterval = 2;
    [SerializeField] float heldDrainMultiplier = 1;

    [Header("Refernences")]
    [SerializeField] GameObject steamBar;
    [SerializeField] SteamContainer steam;
    [SerializeField] GameObject catMesh;
    [SerializeField] Target_Player playerHealth;

    public static PlayerCat PlayerHeldCat;
    public bool holdingCat { get; private set; }
    float healTimer = 0;

    private void Start()
    {
        PlayerHeldCat = this;
        UpdateCat(startHeld);
    }

    private void Update()
    {
        if (healTimer > 0)
        {
            if (holdingCat && playerHealth.damaged)
            {
                healTimer -= Time.deltaTime;
                if (healTimer <= 0)
                //if (healTimer <= 0 && steam.steamAmount > 0)
                {
                    healTimer += healInterval;
                    HealPlayer();
                }
            }
            else
            {
                healTimer = 0;
            }
        }
    }

    void HealPlayer()
    {
        playerHealth.Heal();
    }

    public void PickupCat()
    {
        UpdateCat(true);
        RoomShell.CurrentRoom.contents.LockDoors(false);
    }

    public void DropCat()
    {
        UpdateCat(false);
        CatMovement.ResetCat(PlayerMovement.Instance.transform.position);
        RoomShell.CurrentRoom.contents.LockDoors();
    }

    void UpdateCat(bool value)
    {
        catMesh.SetActive(value);
        steamBar.SetActive(!value);
        holdingCat = value;
        healTimer = value ? healInterval : 0;
        steam.catMultiplier = value ? heldDrainMultiplier : 1;
    }

    public void HideCat()
    {
        gameObject.SetActive(false);
    }
}
