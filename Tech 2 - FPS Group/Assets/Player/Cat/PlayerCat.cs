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
        UpdateCat(startHeld);
    }


    public void PickupCat()
    {
        UpdateCat(true);
    }

    public void DropCat()
    {
        UpdateCat(false);
        CatMovement.ResetCat(PlayerMovement.Instance.transform.position);
    }

    void UpdateCat(bool value)
    {
        steam.drainMultiplier_Cat = value ? drainMultiplierWhileHeld : 1;
        catMesh.SetActive(value);
        steamBar.SetActive(!value);
        holdingCat = value;
    }

    public void HideCat()
    {
        gameObject.SetActive(false);
    }
}
