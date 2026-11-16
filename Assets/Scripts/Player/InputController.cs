using System;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    private static class ActionNames
    {
        public const string Move = "Player/Move";
        public const string Look = "Player/Look";
        public const string Jump = "Player/Jump";
    }
    private InputAction m_moving;
    private InputAction m_look;
    private InputAction m_jump;

    public Vector2 MovingDirection =>  m_moving.ReadValue<Vector2>();
    public Vector2 LookDirection => m_look.ReadValue<Vector2>();
    public bool WasJumpPressed => m_jump.WasPerformedThisFrame();
    
    private void Awake()
    {
        m_moving = InputSystem.actions.FindAction(ActionNames.Move);
        m_look = InputSystem.actions.FindAction(ActionNames.Look);
        m_jump = InputSystem.actions.FindAction(ActionNames.Jump);
    }
    
}
