using UnityEngine;
namespace Paper.States
{
    public class InGameState : IState
    {
        private InputController m_input;
        public InGameState(InputController input)
        {
            m_input = input;
        }
        public void Enter()
        {
            Debug.Log("IN In GameState");
            Time.timeScale = 1f; // for safety measures, it updates timescale here
            m_input.EnablePlayerInput();
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            UnityEngine.Cursor.visible = false;
        }

        public void Update()
        {
        }

        public void Exit()
        {
            m_input.DisablePlayerInput();
        }
    }
}