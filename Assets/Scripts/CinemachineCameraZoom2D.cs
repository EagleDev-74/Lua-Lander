using Unity.Cinemachine;
using UnityEngine;

public class CinemachineCameraZoom2D : MonoBehaviour
{
    private const float NORMAL_ORTHOGRAPHIC_SIZE = 10f;
    
    [SerializeField] private CinemachineCamera cinemachineCamera;
    
    private float _targetOrthographicSize = 30f;

    public static CinemachineCameraZoom2D Instance { get; private set; }

    private void Awake ()
    {
        Instance = this;
    }

    public void Update ()
    {
      float zoomSpeed = 2f;
        cinemachineCamera.Lens.OrthographicSize = Mathf.Lerp (cinemachineCamera.Lens.OrthographicSize, _targetOrthographicSize,Time.deltaTime * zoomSpeed);
        
      
    } 
    
    
    public void SetTargetOurthographicSize (float targetOrthographicSize)
    {
        _targetOrthographicSize = targetOrthographicSize;
    }
    
    public void SetNormalOrthographicSize ()
    {
        SetTargetOurthographicSize (NORMAL_ORTHOGRAPHIC_SIZE);
    }
  
}
