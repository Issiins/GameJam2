using System;
using Paper.States;
using UnityEngine;

namespace Paper
{
    public class UIStateMachine : StateMachine
    {
        [SerializeField] InputController m_input;
        [Header("UI Menu Objects")]
        [SerializeField] GameObject m_craftUI;
        [SerializeField] GameObject m_pauseUI;
        InGameState m_inGameState;
        CraftingState m_craftingState;
        PauseState m_pauseState;

        private void Awake()
        {
            InitStates();
            ChangeState(m_inGameState);
        }
        private void InitStates()
        {
            m_craftingState = new CraftingState(m_craftUI, m_input);
            m_pauseState = new PauseState(m_pauseUI, m_input);
            m_inGameState = new InGameState(m_input);
        }
        public void Resume() => ChangeState(m_inGameState);
        protected override void CheckTransition()
        {
            if (m_input.WasPausePressed)
            {
                ChangeState(CurrentState == m_inGameState ? m_pauseState : m_inGameState);
                return;
            }
            if (m_input.WasCraftingPressed && CurrentState != m_pauseState)
            {
                ChangeState(CurrentState == m_inGameState ? m_craftingState : m_inGameState);
            }
        }
    }
}