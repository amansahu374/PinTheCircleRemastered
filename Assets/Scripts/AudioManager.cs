using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioClip fireSound;
    public AudioClip walkSound;
    public AudioClip menuSound;
    public AudioClip ambientSound;

    public AudioSource bGAudio;
    public AudioSource fGAudio;

    private void Awake()
    {
        instance = this;
    }

    public void PlayFireSound()
    {
        fGAudio.clip = fireSound;
        fGAudio.loop = false;
        fGAudio.Play();
    }
    public void PlayMenuSound()
    {
        bGAudio.clip = menuSound;
        bGAudio.Play();
    }
    public void PlayBGSound()
    {
        bGAudio.clip = ambientSound;
        bGAudio.Play();
    }
    public void PlayWalkSound()
    {
        fGAudio.clip = walkSound;
        fGAudio.loop = true;
        fGAudio.Play();
    }
    
    public void StopWalkSound()
    {
        fGAudio.clip = walkSound;
        fGAudio.loop = false;
        fGAudio.Stop();
    }

}
