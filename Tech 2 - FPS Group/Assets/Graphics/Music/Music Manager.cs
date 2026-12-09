using UnityEngine;
using UnityEngine.Assertions.Must;

public class MusicManager : MonoBehaviour
{
    [SerializeField] AudioSource[] levels;
    [SerializeField] float transitionSpeed = 1;

    int lastLevel;
    int currentLevel;
    float progress;

    static MusicManager singleton;

    private void Start()
    {
        singleton = this;
        for(int i = 0; i < levels.Length; i++)
        {
            if (i > 0)
            {
                levels[i].volume = 0;
            }
        }
    }

    private void Update()
    {
        if (progress > 0)
        {
            progress -= transitionSpeed * Time.deltaTime;
            if (progress < 0)
            {
                progress = 0;
                levels[lastLevel].mute = true;
            }
            levels[lastLevel].volume = progress;
            levels[currentLevel].volume = 1 - progress;
        }
    }

    public static void TransitionSong(int i)
    {
        singleton.Transition(i);
    }

    void Transition(int i)
    {
        if (i > levels.Length || i < 0) return;

        levels[lastLevel].mute = true;
        lastLevel = currentLevel;
        currentLevel = i;
        levels[i].mute = false;
        levels[i].volume = 0;
        levels[lastLevel].mute = false;
        levels[lastLevel].volume = 1;
        progress = 1;
    }
}
