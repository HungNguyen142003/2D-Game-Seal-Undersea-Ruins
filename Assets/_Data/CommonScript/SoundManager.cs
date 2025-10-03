using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : HungMonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip musicClip;

    [Header("UI Buttons")]
    [SerializeField] private GameObject soundOnButton;
    [SerializeField] private GameObject soundOffButton;
    private bool isMusicPlaying = true;

    protected override void Start()
    {
        if (musicClip != null)
        {
            audioSource.clip = musicClip;
        }

        audioSource.Play();
        UpdateButtonState();
    }

    public void ToggleMusic()
    {
        if (isMusicPlaying)
        {
            audioSource.Pause();
        }
        else
        {
            audioSource.Play();
        }

        isMusicPlaying = !isMusicPlaying;
        UpdateButtonState();
    }

    public void ChangeMusic(AudioClip newClip)
    {
        audioSource.Stop();
        audioSource.clip = newClip;
        audioSource.Play();
        isMusicPlaying = true;
        UpdateButtonState();
    }

    private void UpdateButtonState()
    {
        if (soundOnButton != null && soundOffButton != null)
        {
            soundOnButton.SetActive(isMusicPlaying);
            soundOffButton.SetActive(!isMusicPlaying);
        }
    }
}
