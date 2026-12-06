using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class LandedUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI titleTextMesh;
        [SerializeField] private TextMeshProUGUI stateTextMesh;
        [SerializeField] private TextMeshProUGUI nextButtonTextMesh;
        [SerializeField] private Button nextButton;

        private Action _nextButtonClickAction;
    
        private void Awake ()
        {
            nextButton.onClick.AddListener (() =>
            {
                _nextButtonClickAction ();
            });
        }
        private void Start ()
        {
            Lander.Instance.OnLanded += Lander_OnLanded;
            Hide ();
        }

        private void Lander_OnLanded (object sender, Lander.OnLandedEventArguments e)
        {
            if (e.landingType == Lander.LandingType.Success)
            {
                titleTextMesh.SetText ("SUCCESSFUL LANDING!");
                nextButtonTextMesh.SetText ("CONTINUE");
                _nextButtonClickAction = GameManager.Instance.GoToNextLevel;
            
            }
            else
            {
                titleTextMesh.SetText ("CRASHED!".Red (prefix: false));
                nextButtonTextMesh.SetText ("RETRY");
                _nextButtonClickAction = GameManager.Instance.RestartLevel;
            }

            stateTextMesh.SetText ($"{Mathf.Round (e.landingSpeed)}\n" +
                                   $" {Mathf.Round (e.dotVector)}\n" +
                                   $"x{e.scoreMultiplier}\n" +
                                   $"{e.score}");
            Show ();
        }

        private void Show ()
        {
            gameObject.SetActive (true);
            nextButton.Select ();
        }

        private void Hide ()
        {
            gameObject.SetActive (false);
        }
    
    }
}