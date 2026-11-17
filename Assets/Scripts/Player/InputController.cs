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
        public const string Interact = "Player/Interact";
        public const string Crafting = "Player/Crafting";
    }
    private InputAction m_moving;
    private InputAction m_look;
    private InputAction m_jump;
    private InputAction m_interact;
    private InputAction m_crafting;

    public Vector2 MovingDirection =>  m_moving.ReadValue<Vector2>();
    public Vector2 LookDirection => m_look.ReadValue<Vector2>();
    public bool WasJumpPressed => m_jump.WasPressedThisFrame();
    public bool WasInteractPressed => m_interact.WasPressedThisFrame();
    public bool WasCraftingPressed => m_interact.WasPressedThisFrame();
    
    private void Awake()
    {
        m_moving = InputSystem.actions.FindAction(ActionNames.Move);
        m_look = InputSystem.actions.FindAction(ActionNames.Look);
        m_jump = InputSystem.actions.FindAction(ActionNames.Jump);
        m_interact = InputSystem.actions.FindAction(ActionNames.Interact);
        m_crafting = InputSystem.actions.FindAction(ActionNames.Crafting);
    }

    public void EnableInput()
    {
        InputSystem.actions.Enable();
    }

    public void DisableInput()
    {
        InputSystem.actions.Disable();
    }
}
