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
        public const string Crafting = "UI/Crafting";
        public const string ScrollUp = "Player/ScrollNext";
        public const string ScrollDown = "Player/ScrollPrevious";
        public const string Spawn =  "Player/Spawn";
    }

    private static class InputMapNames
    {
        public const string Player = "Player";
        public const string UI = "UI";
    }
    private InputAction m_moving;
    private InputAction m_look;
    private InputAction m_jump;
    private InputAction m_interact;
    private InputAction m_crafting;
    private InputAction m_scrollNext;
    private InputAction m_scrollPrevious;
    private InputAction m_spawn;

    public Vector2 MovingDirection =>  m_moving.ReadValue<Vector2>();
    public Vector2 LookDirection => m_look.ReadValue<Vector2>();
    public bool WasJumpPressed => m_jump.WasPressedThisFrame();
    public bool WasInteractPressed => m_interact.WasPressedThisFrame();
    public bool WasCraftingPressed => m_crafting.WasPressedThisFrame();
    public bool WasScrollForward => m_scrollNext.WasPerformedThisFrame();
    public bool WasScrollDown => m_scrollPrevious.WasPerformedThisFrame();
    public bool WasSpawnPressed => m_spawn.WasPressedThisFrame();
    
    private void Awake()
    {
        m_moving = InputSystem.actions.FindAction(ActionNames.Move);
        m_look = InputSystem.actions.FindAction(ActionNames.Look);
        m_jump = InputSystem.actions.FindAction(ActionNames.Jump);
        m_interact = InputSystem.actions.FindAction(ActionNames.Interact);
        m_crafting = InputSystem.actions.FindAction(ActionNames.Crafting);
        m_scrollNext = InputSystem.actions.FindAction(ActionNames.ScrollUp);
        m_scrollPrevious = InputSystem.actions.FindAction(ActionNames.ScrollDown);
        m_spawn = InputSystem.actions.FindAction(ActionNames.Spawn);
    }

    public void EnablePlayerInput()
    {
        InputSystem.actions.FindActionMap(InputMapNames.Player).Enable();
    }

    public void DisablePlayerInput()
    {
        InputSystem.actions.FindActionMap(InputMapNames.Player).Disable();
    }
    public void EnableAllInputs()
    {
        InputSystem.actions.Enable();
    }

    public void DisableAllInputs()
    {
        InputSystem.actions.Disable();
    }
}
