using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinObject : MonoBehaviour
{
    public void TriggerWin()
    {
        SceneManager.LoadScene("Win Scene");
    }
}
