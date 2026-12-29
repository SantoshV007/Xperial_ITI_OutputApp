using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioLibrary : MonoBehaviour
{
    [SerializeField]
    private List<AudioClip> S3_AudioClipList = new List<AudioClip>();

    public List<AudioClip> SoundEffects_AudioClipList = new List<AudioClip>();
    public AudioSource audioSource;
    public AudioSource audioSourceVO;

    public float playS3AudioClips(AudioClip clip/*string audioClipName*/)
    {
        //AudioClip clip = null;

        //foreach(AudioClip a in S3_AudioClipList)
        //{
        //    if(a.name == audioClipName)
        //    {
        //        clip = a;
        //    }
        //}

        if (clip != null)
        {
            audioSourceVO.Stop();
            audioSourceVO.clip = clip;
            audioSourceVO.Play();
            return audioSourceVO.clip.length;
        }
        else
        {
            return -1;
        }
    }
    public float playS3AudioClip(string audioClipName)
    {
        AudioClip clip = null;

        foreach (AudioClip a in S3_AudioClipList)
        {
            if (a.name == audioClipName)
            {
                clip = a;
            }
        }

        if (clip != null)
        {
            audioSourceVO.Stop();
            audioSourceVO.clip = clip;
            audioSourceVO.Play();
            return audioSourceVO.clip.length;
        }
        else
        {
            return -1;
        }
    }
    public float playSoundEffectAudioClip(string audioClipName)
    {
        AudioClip clip = null;

        foreach (AudioClip a in SoundEffects_AudioClipList)
        {
            if (a.name == audioClipName)
            {
                clip = a;
            }
        }

        if (clip != null)
        {
            audioSource.Stop();
            audioSource.clip = clip;
            audioSource.Play();
            return audioSource.clip.length;
        }
        else
        {
            return -1;
        }
    }

    public void stops3AudioClip()
    {
        if (audioSourceVO.isPlaying)
        {
            audioSourceVO.Stop();
        }
    }
  
    //public AudioClip getAudioClip(string audioClipName)
    //{
    //    AudioClip clip = null;

    //    foreach (AudioClip a in S3_AudioClipList)
    //    {
    //        if (a.name == audioClipName)
    //        {
    //            clip = a;
    //            return clip;
    //        }
    //    }

    //    return clip;

    //}

}
