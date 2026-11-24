using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Math
{
    public class MathUtilities : MonoBehaviour
    {
        [Header("General Settings")]
        [SerializeField] private Transform m_targetPosition;
        [SerializeField] private InputController m_inputController;
        [Header("Variables")]
        [SerializeField] private Variables m_variables;
        [SerializeField] private float m_timeOfAction;
        [SerializeField] private float m_percentage;
        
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
            action();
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
            if (m_coroutine == null) return;
            StopCoroutine(m_coroutine);
            m_coroutine = null;
        }
        [ContextMenu("MoveTowards Example")]
        public void MoveTowards()
        {
            selectedAction = MoveTowardsExample;
        }
        [ContextMenu("Lerp Example (Ease-out)")]
        public void Lerp()
        {
            selectedAction = LerpExample;
        }
        #endregion
        #region METHOD EXAMPLES
        private void MoveTowardsExample()
        {
            m_objectTransform.position = Vector3.MoveTowards(m_objectTransform.position,m_targetPosition.position,
                m_variables.speed*Time.deltaTime);
        }
        /// <summary>
        /// Easy out
        /// </summary>
        private void LerpExample()
        {
            m_objectTransform.position = Vector3.Lerp(m_objectTransform.position,m_targetPosition.position, m_percentage);
        }
        #endregion

        private void OnDisable()
        {
            StopAction();
        }
    }
}