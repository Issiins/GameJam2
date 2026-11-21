using UnityEngine;
namespace Paper.States
{
    public class PauseState : IState
    {
        private readonly GameObject m_pausePanel;
        private readonly InputController m_inputController;

        public PauseState(GameObject pausePanel, InputController inputController)
        {
            m_pausePanel = pausePanel;
            m_inputController = inputController;
        }

        public void Enter()
        {
            m_pausePanel.SetActive(true);
            Time.timeScale = 0f;
            m_inputController.DisablePlayerInput();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Update()
        {
        }

        public void Exit()
        {
            m_pausePanel.SetActive(false);
            Time.timeScale = 1f;
            m_inputController.EnablePlayerInput();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}