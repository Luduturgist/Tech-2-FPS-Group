using UnityEngine;
using UnityEngine.SceneManagement;

public class WinUI : MonoBehaviour
{
    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Start()
    {
        MenuMusic.SetMenuMusic(true);
    }

    public void RestartButton()
    {
        SceneManager.LoadScene(1);
        MenuMusic.SetMenuMusic(false);
    }

    public void QuitButton()
    {
        Application.Quit();
    }

    public void OpenCredits()
    {
        SceneManager.LoadScene("Credits");
    }
}
