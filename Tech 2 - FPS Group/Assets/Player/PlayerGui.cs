using UnityEngine;
using UnityEngine.UI;

public class PlayerGui : MonoBehaviour
{
    [SerializeField] Image steamBar;
    [SerializeField] SteamContainer steamContainer;
    [SerializeField] GameObject sadSteamBar;
    [SerializeField] GameObject catSteamBar;

    private void Start()
    {
        UpdateSteamUI();
    }

    void Update()
    {
        steamBar.fillAmount = steamContainer.steamAmount / steamContainer.maxSteam;
    }

    public void UpdateSteamUI()
    {
        bool cat = PlayerCat.PlayerHeldCat.holdingCat;
        sadSteamBar.SetActive(!cat);
        catSteamBar.SetActive(cat);
    }
}
