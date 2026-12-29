using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundMusicPlayer : MonoBehaviour
{
    [Header("Music")]
    [SerializeField, Tooltip("Audio clips played as background music, in playlist order.")]
    private List<AudioClip> musicClips = new List<AudioClip>();

    [Header("Playback")]
    [SerializeField, Tooltip("AudioSource used for playback. Created automatically if left empty.")]
    private AudioSource audioSource;

    [SerializeField] private bool playOnStart = true;
    [SerializeField] private bool loopPlaylist = true;
    [SerializeField] private bool shuffle = false;
    [SerializeField] private bool startRandomTrack = false;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    private readonly List<int> playOrder = new List<int>();
    private int playOrderIndex;
    private int currentIndex = -1;
    private bool isPlayingMusic;
    private bool isPaused;
    private Coroutine trackWatcher;

    public bool IsPlaying => audioSource != null && audioSource.isPlaying;
    public bool IsPaused => isPaused;
    public int CurrentIndex => currentIndex;
    public AudioClip CurrentClip => audioSource != null ? audioSource.clip : null;
    public IReadOnlyList<AudioClip> Clips => musicClips;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = volume;

        audioSource.ignoreListenerPause = false;
    }

    private void Start()
    {
        if (playOnStart)
            PlayPlaylist();
    }

    private void OnDisable()
    {
        if (trackWatcher != null)
        {
            StopCoroutine(trackWatcher);
            trackWatcher = null;
        }
    }

    public void PlayPlaylist()
    {
        if (musicClips == null || musicClips.Count == 0)
            return;

        BuildPlayOrder();

        if (playOrder.Count == 0)
            return;

        if (startRandomTrack)
            playOrderIndex = Random.Range(0, playOrder.Count);

        currentIndex = playOrder[playOrderIndex];
        PlayCurrentClip();
    }

    public void Play()
    {
        if (musicClips == null || musicClips.Count == 0)
            return;

        if (isPaused)
        {
            isPaused = false;
            isPlayingMusic = true;
            audioSource.UnPause();
            return;
        }

        if (isPlayingMusic && audioSource.isPlaying)
            return;

        if (currentIndex >= 0 && currentIndex < musicClips.Count && musicClips[currentIndex] != null)
            PlayCurrentClip();
        else
            PlayPlaylist();
    }

    public void Pause()
    {
        if (audioSource == null || !audioSource.isPlaying)
            return;

        isPaused = true;
        audioSource.Pause();
    }

    public void Stop()
    {
        isPlayingMusic = false;
        isPaused = false;

        if (trackWatcher != null)
        {
            StopCoroutine(trackWatcher);
            trackWatcher = null;
        }

        if (audioSource != null)
            audioSource.Stop();
    }

    public void PlayNext()
    {
        if (musicClips == null || musicClips.Count == 0)
            return;

        if (playOrder.Count == 0)
            BuildPlayOrder();

        if (playOrder.Count == 0)
            return;

        playOrderIndex++;

        if (playOrderIndex >= playOrder.Count)
        {
            if (!loopPlaylist)
            {
                Stop();
                return;
            }

            if (shuffle)
                ShufflePlayOrder();

            playOrderIndex = 0;
        }

        currentIndex = playOrder[playOrderIndex];
        PlayCurrentClip();
    }

    public void PlayPrevious()
    {
        if (musicClips == null || musicClips.Count == 0)
            return;

        if (playOrder.Count == 0)
            BuildPlayOrder();

        if (playOrder.Count == 0)
            return;

        playOrderIndex--;

        if (playOrderIndex < 0)
        {
            if (!loopPlaylist)
            {
                playOrderIndex = 0;
            }
            else
            {
                playOrderIndex = playOrder.Count - 1;
            }
        }

        currentIndex = playOrder[playOrderIndex];
        PlayCurrentClip();
    }

    public void PlayTrack(int index)
    {
        if (musicClips == null || index < 0 || index >= musicClips.Count || musicClips[index] == null)
            return;

        if (playOrder.Count == 0)
            BuildPlayOrder();

        int orderPosition = playOrder.IndexOf(index);
        if (orderPosition >= 0)
            playOrderIndex = orderPosition;

        currentIndex = index;
        PlayCurrentClip();
    }

    public void SetVolume(float value)
    {
        volume = Mathf.Clamp01(value);
        if (audioSource != null)
            audioSource.volume = volume;
    }

    public float GetVolume()
    {
        return volume;
    }

    public void SetShuffle(bool value)
    {
        if (shuffle == value)
            return;

        shuffle = value;
        BuildPlayOrder();
    }

    private void PlayCurrentClip()
    {
        AudioClip clip = musicClips[currentIndex];
        if (clip == null)
        {
            PlayNext();
            return;
        }

        if (trackWatcher != null)
        {
            StopCoroutine(trackWatcher);
            trackWatcher = null;
        }

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.loop = false;
        audioSource.volume = volume;

        isPaused = false;
        isPlayingMusic = true;

        audioSource.Play();
        trackWatcher = StartCoroutine(WatchTrackEnd(clip));
    }

    private IEnumerator WatchTrackEnd(AudioClip clip)
    {
        yield return null;

        while (audioSource != null && audioSource.clip == clip && isPlayingMusic)
        {
            if (!isPaused && !audioSource.isPlaying)
                break;

            yield return null;
        }

        trackWatcher = null;

        if (audioSource != null && audioSource.clip == clip && isPlayingMusic && !isPaused)
            PlayNext();
    }

    private void BuildPlayOrder()
    {
        playOrder.Clear();

        if (musicClips != null)
        {
            for (int i = 0; i < musicClips.Count; i++)
            {
                if (musicClips[i] != null)
                    playOrder.Add(i);
            }
        }

        if (shuffle)
            ShufflePlayOrder();

        playOrderIndex = 0;
    }

    private void ShufflePlayOrder()
    {
        for (int i = playOrder.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = playOrder[i];
            playOrder[i] = playOrder[j];
            playOrder[j] = temp;
        }
    }
}
