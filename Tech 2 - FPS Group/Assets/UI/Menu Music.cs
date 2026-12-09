using UnityEngine;

public class MenuMusic : MonoBehaviour
{
    [SerializeField] AudioSource music;

    static MenuMusic MusicSingleton;

    private void Start()
    {
        if (MusicSingleton == null)
        {
            MusicSingleton = this;
            DontDestroyOnLoad(gameObject);
            music.Play();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static void SetMenuMusic(bool value)
    {
        MusicSingleton.SetMusic(value);
    }

    void SetMusic(bool value)
    {
        if (value)
        {
            if (!music.isPlaying)
            {
                music.Play();
            }
        }
        else
        {
            music.Stop();
        }
    }
}
