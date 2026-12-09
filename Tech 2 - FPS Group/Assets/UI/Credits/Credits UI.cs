using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsUI : MonoBehaviour
{
    private void Start()
    {
        MenuMusic.SetMenuMusic(true);
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene(0);
    }
}
