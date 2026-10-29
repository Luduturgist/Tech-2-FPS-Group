using UnityEngine;
using UnityEngine.UI;

public class PlayerGui : MonoBehaviour
{
    [SerializeField] Image steamBar;
    [SerializeField] SteamContainer steamContainer;

    void Update()
    {
        steamBar.fillAmount = steamContainer.steamAmount / steamContainer.maxSteam;
    }

}
