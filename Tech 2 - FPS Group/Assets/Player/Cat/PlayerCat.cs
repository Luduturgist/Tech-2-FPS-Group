using Unity.VisualScripting;
using UnityEngine;

public class PlayerCat : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] float drainMultiplierWhileHeld = 0.3f;
    [SerializeField] bool startHeld;

    [Header("Refernences")]
    [SerializeField] GameObject steamBar;
    [SerializeField] SteamContainer steam;
    [SerializeField] GameObject catMesh;

    public static PlayerCat PlayerHeldCat;
    public bool holdingCat { get; private set; }

    private void Start()
    {
        PlayerHeldCat = this;
        if (startHeld)
        {
            PickupCat();
        }
        else
        {
            DropCat();
        }
    }


    public void PickupCat()
    {
        UpdateCat(true);
    }

    public void DropCat()
    {
        UpdateCat(false);
    }

    void UpdateCat(bool value)
    {
        steam.drainMultiplier = value ? drainMultiplierWhileHeld : 1;
        catMesh.SetActive(value);
        steamBar.SetActive(!value);
        holdingCat = value;
    }
}
