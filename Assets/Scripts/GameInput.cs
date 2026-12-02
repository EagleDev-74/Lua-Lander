using UnityEngine;

public class GameInput : MonoBehaviour
{
    private InputSystem_Actions _inputActions;
    
    public static GameInput Instance{ get; private set; }

    private void Awake ()
    {
        Instance = this;
        
        _inputActions = new InputSystem_Actions ();
        _inputActions.Enable ();
    }

    private void OnDestroy ()
    {
        _inputActions.Disable ();
    }

    public bool IsUpActionPressed ()
    {
        return _inputActions.Player.LanderUp.IsPressed ();
    }
    
    public bool IsLeftActionPressed ()
    {
        return _inputActions.Player.LanderLeft.IsPressed ();
    }
    
    public bool IsRightActionPressed ()
    {
        return _inputActions.Player.LanderRight.IsPressed ();
    }

    public Vector2 GetMovementInputVector ()
    {
        return _inputActions.Player.Movement.ReadValue<Vector2> ();
    }
}
