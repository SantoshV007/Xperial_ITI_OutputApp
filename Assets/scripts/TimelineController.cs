using UnityEngine;
using UnityEngine.Playables;

public class TimelineController : MonoBehaviour
{
    public PlayableDirector playableDirector;

    private double pausedTime;

    public void Pause()
    {
        if (playableDirector == null)
        {
            Debug.LogError("PlayableDirector is not assigned.");
            return;
        }

        // Capture current time before pausing
        pausedTime = playableDirector.time;
        playableDirector.Pause();
    }

    public void Resume()
    {
        if (playableDirector == null)
        {
            Debug.LogError("PlayableDirector is not assigned.");
            return;
        }

        playableDirector.time = pausedTime;
        playableDirector.Resume();
    }
}
