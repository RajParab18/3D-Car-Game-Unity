using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [SerializeField] AudioClip buttonSfx;
    [SerializeField] AudioClip mainMenuMusic;
    [SerializeField] AudioClip level01;

    private AudioSource musicSource;
    private AudioSource uiSource;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        AudioSource[] source = GetComponents<AudioSource>();
        musicSource = source[0];
        uiSource = source[1];
    }

    public void PlayMenuMusic()
    {
        if (musicSource.isPlaying && musicSource.clip == mainMenuMusic)
            return;
        musicSource.clip = mainMenuMusic;
        musicSource.playOnAwake = true;
        musicSource.loop = true;
        musicSource.volume = 0.4f;
        musicSource.Play();
    }

    public void PlayLevel01Music()
    {
        musicSource.clip = level01;
        musicSource.playOnAwake = true;
        musicSource.loop = true;
        musicSource.volume = 0.4f;
        musicSource.Play();
    }

    public void StopLevel01Music()
    {
        if(musicSource.isPlaying)
            musicSource.Stop();
    }

    public void PlayButtonSound()
    {
        uiSource.volume = 0.7f;
        uiSource.PlayOneShot(buttonSfx);
    }


}
