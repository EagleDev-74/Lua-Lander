using System;
using UnityEngine;

public class LanderAudio : MonoBehaviour
{

    [SerializeField] private AudioSource thrusterAudioSource;

    private Lander _lander;
    
    private void Awake ()
    {
        _lander = GetComponent<Lander>();
    }

    private void Start ()
    {
        _lander.OnBeforeForce += Lander_OnBeforeForce;
        _lander.OnRightForce += Lander_OnRigthForce;
        _lander.OnUpForce += Lander_OnUpForce;
        _lander.OnLeftForce += Lander_OnLeftForce;
        
        SoundManager.Instance.OnSoundVolumeChanged += SoundManager_OnSoundVolumeChanged;
        
        thrusterAudioSource.Pause();
    }

    private void Lander_OnUpForce (object sender, EventArgs e)
    {
        if (!thrusterAudioSource.isPlaying)
        {
            thrusterAudioSource.Play();
        }
    }
    
    private void Lander_OnLeftForce (object sender, EventArgs e)
    {
        if (!thrusterAudioSource.isPlaying)
        {
            thrusterAudioSource.Play();
        }
    }
    
    private void Lander_OnRigthForce (object sender, EventArgs e)
    {
        if (!thrusterAudioSource.isPlaying)
        {
            thrusterAudioSource.Play();
        }
    }
    
    private void Lander_OnBeforeForce (object sender, EventArgs e)
    {
        thrusterAudioSource.Pause ();
    }

    private void SoundManager_OnSoundVolumeChanged (object sender, EventArgs e)
    {
        thrusterAudioSource.volume = SoundManager.Instance.GetSoundVolumeNormalized ();
    }
}
