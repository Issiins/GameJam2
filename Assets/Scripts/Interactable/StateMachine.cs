using System;
using UnityEngine;

namespace Paper
{
    public abstract class StateMachine : MonoBehaviour
    {
        IState m_currentState;

        protected void Update()
        {
            m_currentState?.Update();
            CheckTransition();
        }
        public void ChangeState(IState newState)
        {
            if(m_currentState == null || m_currentState.Equals(newState)) return;
            m_currentState.Exit();
            m_currentState = newState;
            m_currentState.Enter();
        }
        protected abstract void CheckTransition();
    }
}