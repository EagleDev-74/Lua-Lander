using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
   
    [SerializeField] private AudioClip fuelPickUpAudioClip;
    [SerializeField] private AudioClip coinPickUpAudioClip;
    [SerializeField] private AudioClip landingSuccessfulAudioClip;
    [SerializeField] private AudioClip crashAudioClip;


    private static int _soundVolume = 5;
    private const int SOUND_VOLUME_MAX = 10;
    
    public event EventHandler OnSoundVolumeChanged;

    public static SoundManager Instance { get; private set; }

    private void Awake ()
    {
        Instance = this;
    }
    
    private void Start ()
    {
        Lander.Instance.OnFuelPickUp += Lander_OnFuelPickUp;
       
        Lander.Instance.OnCoinPickUp += Lander_OnCoinPickUp;
        
        Lander.Instance.OnLanded += Lander_OnLanded;
        
        
    }

    private void Lander_OnFuelPickUp(object sender, EventArgs e)
    {
        if (Camera.main != null) AudioSource.PlayClipAtPoint (fuelPickUpAudioClip, Camera.main.transform.position,  GetSoundVolumeNormalized () );
    }

    private void Lander_OnCoinPickUp(object sender, EventArgs e)
    {
        if (Camera.main != null) AudioSource.PlayClipAtPoint(coinPickUpAudioClip, Camera.main.transform.position, GetSoundVolumeNormalized () );
    }

    private void Lander_OnLanded (object sender, Lander.OnLandedEventArguments e)
    {
        switch (e.landingType)
        {
            case Lander.LandingType.Success:
                if (Camera.main != null) AudioSource.PlayClipAtPoint (landingSuccessfulAudioClip, Camera.main.transform.position, GetSoundVolumeNormalized () );
                break;
            default:
                if (Camera.main != null) AudioSource.PlayClipAtPoint(crashAudioClip, Camera.main.transform.position , GetSoundVolumeNormalized () );
                break;
        }
    }

    public void ChangeSoundVolume ()
    {
        _soundVolume = ( _soundVolume + 1) % SOUND_VOLUME_MAX;
        OnSoundVolumeChanged?.Invoke(this, EventArgs.Empty);
    }
    
    public int GetSoundVolume()
    {
        return _soundVolume;
    }
    
    public float GetSoundVolumeNormalized ()
    {
        return (float) _soundVolume / SOUND_VOLUME_MAX;
    }
}
