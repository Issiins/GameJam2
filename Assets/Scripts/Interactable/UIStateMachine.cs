using System;
using Paper.States;
using UnityEngine;

namespace Paper
{
    public class UIStateMachine : StateMachine
    {
        [SerializeField] InputController m_input;
        [SerializeField] GameObject m_craftUI;
        InGameState m_inGameState;
        CraftingState m_craftingState;
        bool m_inMenu;

        private void Awake()
        {
            InitStates();
            ChangeState(m_inGameState);
        }

        private void InitStates()
        {
            m_craftingState = new CraftingState(m_craftUI, m_input);
            m_inGameState = new InGameState(m_input);
        }
        
        
        protected override void CheckTransition()
        {
            if (!m_input.WasCraftingPressed) return;
            ChangeState(!m_inMenu ? m_craftingState : m_inGameState);
            m_inMenu = !m_inMenu;
        }
    }
}