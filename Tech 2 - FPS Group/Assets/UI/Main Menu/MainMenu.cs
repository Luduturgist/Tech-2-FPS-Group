using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void Start()
    {
        MenuMusic.SetMenuMusic(true);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(1);
        MenuMusic.SetMenuMusic(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void OpenCredits()
    {
        SceneManager.LoadScene("Credits");
    }
}
