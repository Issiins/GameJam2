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
        public const string Rotate = "Player/Attack";
        public const string Interact = "Player/Interact";
        public const string Crafting = "UI/Crafting";
        public const string Pause =  "UI/Pause";
        public const string ScrollUp = "Player/ScrollNext";
        public const string ScrollDown = "Player/ScrollPrevious";
        public const string Scroll = "Player/Scroll";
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
    private InputAction m_pause;
    private InputAction m_scroll;
    private InputAction m_rotate;

    public Vector2 MovingDirection =>  m_moving.ReadValue<Vector2>();
    public Vector2 LookDirection => m_look.ReadValue<Vector2>();
    public Vector2 ScrollDirection => m_scroll.ReadValue<Vector2>();
    public bool WasJumpPressed => m_jump.WasPressedThisFrame();
    public bool WasInteractPressed => m_interact.WasPressedThisFrame();
    public bool WasCraftingPressed => m_crafting.WasPressedThisFrame();
    public bool WasScrollForward => m_scrollNext.WasPerformedThisFrame();
    public bool WasScrollDown => m_scrollPrevious.WasPerformedThisFrame();
    public bool WasPausePressed => m_pause.WasPressedThisFrame();
    public bool WasRotatePressed => m_rotate.WasPressedThisFrame();
    public bool WasRotateReleased => m_rotate.WasReleasedThisFrame();
    
    private void Awake()
    {
        m_moving = InputSystem.actions.FindAction(ActionNames.Move);
        m_look = InputSystem.actions.FindAction(ActionNames.Look);
        m_jump = InputSystem.actions.FindAction(ActionNames.Jump);
        m_interact = InputSystem.actions.FindAction(ActionNames.Interact);
        m_crafting = InputSystem.actions.FindAction(ActionNames.Crafting);
        m_scrollNext = InputSystem.actions.FindAction(ActionNames.ScrollUp);
        m_scrollPrevious = InputSystem.actions.FindAction(ActionNames.ScrollDown);
        m_pause = InputSystem.actions.FindAction(ActionNames.Pause);
        m_rotate = InputSystem.actions.FindAction(ActionNames.Rotate);
        m_scroll = InputSystem.actions.FindAction(ActionNames.Scroll);
        EnableAllInputs();
    }

    public void EnablePlayerInput()
    {
        InputSystem.actions.FindActionMap(InputMapNames.Player).Enable();
    }

    public void DisablePlayerInput()
    {
        InputSystem.actions.FindActionMap(InputMapNames.Player).Disable();
    }

    public void DisableUIInputs()
    {
        InputSystem.actions.FindAction(ActionNames.Crafting).Disable();
        InputSystem.actions.FindAction(ActionNames.Interact).Disable();
    }
    public void EnableUIInputs()
    {
        InputSystem.actions.FindAction(ActionNames.Crafting).Enable();
        InputSystem.actions.FindAction(ActionNames.Interact).Enable();
    }
    public void EnableAllInputs()
    {
        EnablePlayerInput();
        EnableUIInputs();
    }

    public void DisableAllInputs()
    {
        DisablePlayerInput();
        DisableUIInputs();
    }
}
