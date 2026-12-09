using System;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private AudioSource _musicAudioSource;
    private static float _musicTime;
    private static int _musicVolume = 5;
    private const int MUSIC_VOLUME_MAX = 10;
    
    public event EventHandler OnMusicVolumeChanged;

    public static MusicManager Instance { get; private set; }
    
    
    private void Awake ()
    {
        Instance = this;
        
        _musicAudioSource = GetComponent<AudioSource> ();
        _musicAudioSource.time = _musicTime;
    }
    
    private void Start ()
    {
        _musicAudioSource.volume = GetMusicVolumeNormalized ();
    }

    private void Update ()
    {
        _musicTime = _musicAudioSource.time;
        
    }
    
    public void ChangeMusicVolume ()
    {
        _musicVolume = ( _musicVolume + 1) % MUSIC_VOLUME_MAX;
        _musicAudioSource.volume = GetMusicVolumeNormalized ();
        OnMusicVolumeChanged?.Invoke(this, EventArgs.Empty);
    }
    
    public int GetMusicVolume()
    {
        return _musicVolume;
    }
    
    public float GetMusicVolumeNormalized ()
    {
        return (float) _musicVolume / MUSIC_VOLUME_MAX;
    }
}
