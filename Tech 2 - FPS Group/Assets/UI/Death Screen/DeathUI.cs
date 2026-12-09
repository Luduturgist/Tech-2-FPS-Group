using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DeathUI : MonoBehaviour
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

    public void QuitButton()
    {
        Application.Quit();
    }

    public void RespawnButton()
    {
        SceneManager.LoadScene(PlayerMovement.lastScene);
    }
}
