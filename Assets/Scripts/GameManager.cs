using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private static int _levelNumber = 1;
    [SerializeField] private List <GameLevel> gameLevelList;
    [SerializeField] private CinemachineCamera cinemachineCamera;

    private int _score;
    private float _time;
    private bool _isTimerActive;

    private void Awake ()
    {
        Instance = this;
    }

    private void Start ()
    {
        Lander.Instance.OnCoinPickUp += Lander_OnCoinPickUp;
        Lander.Instance.OnLanded += Lander_OnLanded;
        Lander.Instance.OnStateChanged += Lander_OnStateChanged;

        LoadCurrentLevel ();
    }

    private void Lander_OnStateChanged (object sender, Lander.OnStateChangedEventArgs e)
    {
        _isTimerActive = e.state == Lander.State.Normal;
        if (e.state == Lander.State.Normal)
        {
           cinemachineCamera.Target.TrackingTarget = Lander.Instance.transform;
           CinemachineCameraZoom2D.Instance.SetNormalOrthographicSize ();
        }
       
    }

    private void Update ()
    {
        if (_isTimerActive)
        {
            _time += Time.deltaTime;
        }
    }

    private void Lander_OnLanded (object sender, Lander.OnLandedEventArguments e)
    {
        AddScore (e.score);
    }

    private void Lander_OnCoinPickUp (object sender, EventArgs e)
    {
        AddScore (500);
    }

    private void LoadCurrentLevel ()
    {
        foreach (GameLevel gameLevel in gameLevelList)
        {
            if (gameLevel.GetLevelNumber () == _levelNumber)
            {
                GameLevel spawnedGameLevel = Instantiate (gameLevel, Vector3.zero, Quaternion.identity);
                Lander.Instance.transform.position = spawnedGameLevel.GetLanderStartPosition ();
                cinemachineCamera.Target.TrackingTarget = spawnedGameLevel.GetCameraStartTargetTransform();
                CinemachineCameraZoom2D.Instance.SetTargetOurthographicSize (spawnedGameLevel.GetZoomedOutOrthographicSize ());
            }
        }
    }

    private void AddScore (int addScoreAmount)
    {
        _score += addScoreAmount;
        Debug.Log (_score);
    }

    public int GetScore ()
    {
        return _score;
    }

    public float GetTime ()
    {
        return _time;
    }

    public void GoToNextLevel ()
    {
        _levelNumber++;
        SceneManager.LoadScene (0);
    }

    public void RestartLevel ()
    {
        SceneManager.LoadScene (0);
    }

    public int GetLevelNumber ()
    {
        return _levelNumber;
    }
}