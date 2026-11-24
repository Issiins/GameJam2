using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Math
{
    public class MathUtilities : MonoBehaviour
    {
        [SerializeField] private Variables m_variables;
        [SerializeField] private InputController m_inputController;
        [SerializeField] private float m_timeOfAction;
        [SerializeField] private Transform m_targetPosition;
        private Action selectedAction;
        private Transform m_objectTransform;
        private Vector3 m_startingPosition;
        private Coroutine m_coroutine;
        private void Awake()
        {
            m_objectTransform = transform;
            m_startingPosition = m_objectTransform.position;
        }
        /// <summary>
        /// Main Function, it runs a function repeatedly for some time  
        /// </summary>
        /// <param name="time">how long the function will run repeatedly in seconds</param>
        /// <param name="action">the function reference</param>
        private IEnumerator DoActionForSecondsRoutine(float time, Action action)
        {
            float spendTime = 0f;
            while (spendTime < time)
            {
                action();
                spendTime += Time.deltaTime;
                yield return null;
            }
        }

        private void DoActionForSeconds(float time, Action action)
        {
            m_coroutine = StartCoroutine(DoActionForSecondsRoutine(time, action));
        }

        private void Update()
        {
            // Keyboard – Space
            if (m_inputController.WasJumpPressed)
            {
                if(selectedAction != null)
                    DoActionForSeconds(m_timeOfAction,selectedAction);
                else
                    Debug.LogWarning("No Action Selected");
            }
        }

        #region BUTTONS
        
        [ContextMenu("Return To Starting Position")]
        private void ReturnToStart()
        {
            m_objectTransform.position = m_startingPosition;
        }
        [ContextMenu("Stop Action")]
        private void StopAction()
        {
            OnDisable();
        }
        [ContextMenu("MoveTowards Example")]
        public void MoveTowards()
        {
            selectedAction = MoveTowardsExample;
        }
        #endregion
        #region METHOD EXAMPLES
        private void MoveTowardsExample()
        {
            m_objectTransform.position = Vector3.MoveTowards(m_objectTransform.position,m_targetPosition.position,
                m_variables.speed*Time.deltaTime);
        }
        #endregion

        private void OnDisable()
        {
            StopCoroutine(m_coroutine);
        }
    }
}