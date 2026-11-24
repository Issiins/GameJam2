using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

namespace Paper.States
{
    public class CraftingState : IState
    {
        private GameObject m_craftingPanel;
        private InputController m_inputController;

        public CraftingState(GameObject craftingPanel, InputController inputController)
        {
            m_craftingPanel = craftingPanel;
            m_inputController = inputController;
        }
        public void Enter()
        {
            Debug.Log("IN CraftingState");
            m_craftingPanel?.SetActive(true);
            Time.timeScale = 0f;
            m_inputController.DisablePlayerInput();
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;
        }

        public void Update()
        {
        }

        public void Exit()
        {
            m_craftingPanel?.SetActive(false);
            Time.timeScale = 1f;
            m_inputController.EnablePlayerInput();
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            UnityEngine.Cursor.visible = false ;
        }
    }
}