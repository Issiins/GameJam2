using System;
using UnityEngine;

namespace Paper
{
    public abstract class StateMachine : MonoBehaviour
    {
        private IState m_currentState;
        protected IState CurrentState => m_currentState; 
        protected void Update()
        {
            m_currentState?.Update();
            CheckTransition();
        }
        protected void ChangeState(IState newState)
        {
            if(newState == null || m_currentState == newState) return;
            m_currentState?.Exit();
            m_currentState = newState;
            m_currentState.Enter();
        }
        protected abstract void CheckTransition();
    }
}