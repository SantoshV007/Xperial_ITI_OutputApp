using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class PauseScript : MonoBehaviour
{
    public AudioSource[] audioSource;
    public GameObject PauseBtn;
    public GameObject ResumeBtn;
    public GameObject HomeBtn;
    public GameObject QuitBtn;
    public AudioLibrary audioLibrary_S3;


    private List<AudioSource> activeAudioSources;
    private List<VideoPlayer> activeVideoPlayers;

    public void StopPlayBtn(bool ispause)
    {
        HomeBtn.SetActive(CommonScript.isLargeDemo);
        if (QuitBtn!=null)
        {
            QuitBtn.SetActive(true);
        }
        HomeBtn.SetActive(true);
        if (ispause)
        {

            activeAudioSources = getActiveAudioSources();
            activeVideoPlayers = getActiveVideoPlayers();

            PlayButtonSound();
            PauseBtn.SetActive(false);
            ResumeBtn.SetActive(true);
            for (int i = 0; i < audioSource.Length; i++)
            {
                audioSource[i].Pause();
            }
            Time.timeScale = 0;

            if (activeAudioSources != null)
            {
                foreach (AudioSource audioSource in activeAudioSources)
                {
                    audioSource.Pause();
                }
            }
            if (activeVideoPlayers != null)
            {
                foreach (VideoPlayer videoPlayer in activeVideoPlayers)
                {
                    videoPlayer.Pause();
                }
            }

        }
        else
        {
            PauseBtn.SetActive(true);
            ResumeBtn.SetActive(false);
            for (int i = 0; i < audioSource.Length; i++)
            {
                audioSource[i].UnPause();
            }
            Time.timeScale = 1;

            if (activeAudioSources != null)
            {
                foreach (AudioSource audioSource in activeAudioSources)
                {
                    audioSource.Play();
                }
            }
            if (activeVideoPlayers != null)
            {
                foreach (VideoPlayer videoPlayer in activeVideoPlayers)
                {
                    videoPlayer.Play();
                }
            }

        }
    }

    private List<AudioSource> getActiveAudioSources()
    {
        List<AudioSource> activeAudio = new List<AudioSource>();

        var allAudioSources = FindObjectsByType( typeof(AudioSource), FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (AudioSource audioSource in allAudioSources)
        {
            if (audioSource.isPlaying)
            {
                activeAudio.Add(audioSource);
            }
        }


        return activeAudio;
    }

    private List<VideoPlayer> getActiveVideoPlayers()
    {
        List<VideoPlayer> players = new List<VideoPlayer>();

        var allVideoPlayers = FindObjectsByType(typeof(VideoPlayer), FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (VideoPlayer videoPlayer in allVideoPlayers)
        {
            if (videoPlayer.isPlaying)
            {
                players.Add(videoPlayer);
            }
        }


        return players;
    }

    public void PlayButtonSound()
    {
        audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
    }
    public void SkipBtn()
    {
        for (int i = 0; i < audioSource.Length; i++)
        {
            audioSource[i].Pause();
        }

        StartCoroutine(SkipBtnWait());
      
    }
    public void HomeExitBtn()
    {
        SceneManager.LoadSceneAsync("Level_Selector");
    }
    IEnumerator SkipBtnWait()
    {
        
        yield return new WaitForSeconds(1f);
        if (CommonScript.isLargeDemo)
        {
            SceneManager.LoadSceneAsync("Level_2");
        }
        else
        {
            SceneManager.LoadSceneAsync("Level_5");
        }
    }
    public void AppExitBtn()
    {
        Application.Quit();
    }
}
