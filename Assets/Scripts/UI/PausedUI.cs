using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class PausedUI : MonoBehaviour
    {
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button soundVolumeButton;
        [SerializeField] private TextMeshProUGUI soundVolumeTextMesh;
        [SerializeField] private Button musicVolumeButton;
        [SerializeField] private TextMeshProUGUI musicVolumeTextMesh;

        private void Awake ()
        {
           soundVolumeButton.onClick.AddListener (() =>
           {
               SoundManager.Instance.ChangeSoundVolume ();
               soundVolumeTextMesh.SetText ("SOUND " + SoundManager.Instance.GetSoundVolume ());
           });
           
           musicVolumeButton.onClick.AddListener (() =>
           {
               MusicManager.Instance.ChangeMusicVolume ();
               musicVolumeTextMesh.SetText ("MUSIC " + MusicManager.Instance.GetMusicVolume ());
           });

           resumeButton.onClick.AddListener (() =>
           {
              GameManager.Instance.UnPauseGame ();
           });
         
           mainMenuButton.onClick.AddListener (() =>
           {
             SceneLoader.LoadScene (SceneLoader.Scene.MainMenuScene);
           });
        }

        private void Start ()
        {
            GameManager.Instance.OnGamePaused += GameManager_OnGamePaused;
            GameManager.Instance.OnGameUnPaused += GameManager_OnGameUnPaused;
            
            soundVolumeTextMesh.SetText ("SOUND " + SoundManager.Instance.GetSoundVolume ());
            musicVolumeTextMesh.SetText ("MUSIC " + MusicManager.Instance.GetMusicVolume ());
            Hide ();
        }
        
        private void GameManager_OnGamePaused (object sender, EventArgs e)
        {
            Show ();
        }
        
        private void GameManager_OnGameUnPaused (object sender, EventArgs e)
        {
            Hide ();
        }

        private void Show ()
        {
            gameObject.SetActive (true);
            resumeButton.Select ();
        }
        private void Hide ()
        {
            gameObject.SetActive (false);
        }
    }
}
