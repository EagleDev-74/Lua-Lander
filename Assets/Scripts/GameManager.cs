using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private static int _levelNumber = 1;
    private static int _totalScore  = 0;
    
    public event EventHandler OnGamePaused;
    public event EventHandler OnGameUnPaused;
    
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
        
        GameInput.Instance.OnMenuButtonPressed += GameInput_OnMenuButtonPressed;

        LoadCurrentLevel ();
    }

    public void GameInput_OnMenuButtonPressed (object sender, EventArgs e)
    {
        PauseUnpauseGame ();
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
       GameLevel gameLevel = GetGameLevel ();
       GameLevel spawnedGameLevel = Instantiate (gameLevel, Vector3.zero, Quaternion.identity);
       Lander.Instance.transform.position = spawnedGameLevel.GetLanderStartPosition ();
       cinemachineCamera.Target.TrackingTarget = spawnedGameLevel.GetCameraStartTargetTransform();
       CinemachineCameraZoom2D.Instance.SetTargetOurthographicSize (spawnedGameLevel.GetZoomedOutOrthographicSize ());
    }

    private GameLevel GetGameLevel ()
    {
        foreach (GameLevel gameLevel in gameLevelList)
        {
            if (gameLevel.GetLevelNumber () == _levelNumber)
            {
                return gameLevel;
            }
        }

        return null;
    }

    private void AddScore (int addScoreAmount)
    {
        _score += addScoreAmount;
        Debug.Log (_score);
    }

    public static void ResetStaticData ()
    {
        _levelNumber = 1;
        _totalScore = 0;
    }

    public int GetScore ()
    {
        return _score;
    }

    public float GetTime ()
    {
        return _time;
    }

    public int GetTotalScore ()
    {
        return _totalScore;
    }
    
    public void GoToNextLevel ()
    {
        _levelNumber++;
        _totalScore += _score;

        if (GetGameLevel () == null)
        {
            //No More Levels
            
            SceneLoader.LoadScene (SceneLoader.Scene.GameOverScene);
        }
        else
        {
            // We Still Have More Levels
            
            SceneLoader.LoadScene (SceneLoader.Scene.GameScene);
        }
      
    }

    public void RestartLevel ()
    {
        SceneLoader.LoadScene (SceneLoader.Scene.GameScene);
    }

    public int GetLevelNumber ()
    {
        return _levelNumber;
    }
    
    public void PauseUnpauseGame ()
    {
        if (Time.timeScale == 1f)
        {
            PauseGame ();
        }
        else
        {
            UnPauseGame ();
        }
    }
    public void PauseGame ()
    {
        Time.timeScale = 0f;
        OnGamePaused?.Invoke (this, EventArgs.Empty);
    }
    
    public void UnPauseGame ()
    {
        Time.timeScale = 1f;
        OnGameUnPaused?.Invoke (this, EventArgs.Empty);
    }
}