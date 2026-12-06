using System;
using UnityEngine;

public class GameInput : MonoBehaviour
{    
    public static GameInput Instance{ get; private set; }

    public event EventHandler OnMenuButtonPressed;

    private InputSystem_Actions _inputActions;

    private void Awake ()
    {
        Instance = this;
        
        _inputActions = new InputSystem_Actions ();
        _inputActions.Enable ();
        
        _inputActions.Player.Menu.performed += Menu_performed;
    }

    public void Menu_performed (UnityEngine.InputSystem.InputAction.CallbackContext ctx)
    {
        OnMenuButtonPressed?.Invoke (this, EventArgs.Empty);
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
