using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Math
{
    public class MathUtilities : MonoBehaviour
    {
        [Header("General Settings")]
        [SerializeField] private Transform m_target;
        [SerializeField] private InputController m_inputController;
        [Header("Variables")]
        [SerializeField] private Variables m_variables;
        [SerializeField] private float m_timeOfAction;
        [SerializeField] private float m_percentage;
        
        private Vector3 m_velocity;        
        private float m_elapsed;
        private Action selectedAction;
        private Transform m_objectTransform;
        private Vector3 m_startingPosition;
        private Quaternion m_startingRotation;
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
            m_elapsed = 0f;
            while (m_elapsed < time)
            {
                action();
                m_elapsed += Time.deltaTime;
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
                if (selectedAction != null)
                {
                    StopAction();
                    ReturnToStart();
                    DoActionForSeconds(m_timeOfAction, selectedAction);
                }
                else
                    Debug.LogWarning("No Action Selected");
            }
        }

        #region BUTTONS
        
        [ContextMenu("Return To Starting Position")]
        private void ReturnToStart()
        {
            m_objectTransform.position = m_startingPosition;
            m_objectTransform.rotation = m_startingRotation;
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
        [ContextMenu("Lerp Example (Ease-in)")]
        public void LerpEaseIn()
        {
            selectedAction = LerpEaseInExample;
        }
        [ContextMenu("Smooth Damp Example")]
        public void SmoothDamp()
        {
            selectedAction = SmoothDampExample;
        }
        [ContextMenu("Slerp Example")]
        public void Slerp()
        {
            selectedAction = SlerpExample;
        }
        [ContextMenu("Transform angle value values")]
        public void AngleValues()
        {
            QuaternionRotationValueExample();
        }

        [ContextMenu("Rotate Towards Example")]
        private void RotateTowards()
        {
            selectedAction = RotateTowardsExample;
        }

        [ContextMenu("Rotate Around Example")]
        private void RotateAround()
        {
            selectedAction = RotateAroundExample;
        }
        [ContextMenu("Look At Example")]
        private void LookAt()
        {
            selectedAction = LookAtExample;
        }
        #endregion
        #region METHOD EXAMPLES
        /// <summary>
        /// Moves from point a to point b by selected delta value, until distance to point b is lower than delta time.
        /// In this case is speed * frame time
        /// </summary>
        private void MoveTowardsExample()
        {
            m_objectTransform.position = Vector3.MoveTowards(m_objectTransform.position,m_target.position,
                m_variables.speed*Time.deltaTime);
        }
        /// <summary>
        /// Similar to MoveTowards this also moves by delta value.
        /// Difference is that delta value is percentage distance (from point a to point b) in range [0; 1] 
        /// Easy out
        /// </summary>
        private void LerpExample()
        {
            m_objectTransform.position = Vector3.Lerp(m_objectTransform.position,m_target.position, m_percentage);
        }
        /// <summary>
        /// Easy in
        /// </summary>
        private void LerpEaseInExample()
        {
            float elapsedTimeRatio = Mathf.Clamp01(m_elapsed / m_timeOfAction); // returns value between 0 and 1
            m_objectTransform.position = Vector3.Lerp(m_startingPosition,m_target.position, elapsedTimeRatio*elapsedTimeRatio);
        }
        /// <summary>
        /// Changes velocity of the object while moving towards b point
        /// </summary>
        private void SmoothDampExample()
        {
            m_objectTransform.position = Vector3.SmoothDamp(m_objectTransform.position,m_target.position, ref m_velocity, m_variables.deltaSpeed);
            Debug.Log($"Time elapsed: {m_elapsed} | Current velocity: {m_velocity.magnitude}");
        }
        /// <summary>
        /// Similar to Lerp, however this case move object in spherical vector
        /// </summary>
        private void SlerpExample()
        {
            m_objectTransform.position = Vector3.Slerp(m_objectTransform.position,m_target.position, m_percentage);
        }
        /// <summary>
        /// Similar lerp, but instead of moving, it rotates.
        /// </summary>
        private void RotateTowardsExample()
        {
            m_objectTransform.rotation = Quaternion.RotateTowards(m_objectTransform.rotation, m_target.rotation, m_percentage);
        }
        /// <summary>
        /// Rotates around selected point
        /// </summary>
        private void RotateAroundExample()
        {
            m_objectTransform.RotateAround(Vector3.zero, Vector3.up, 30*Time.deltaTime); // Rotates around world point (0, 0)
            m_objectTransform.RotateAround(transform.position, Vector3.up, 360*Time.deltaTime); // Rotates around own y axis
        }
        /// <summary>
        /// Looks towards the target based on normal vector
        /// </summary>
        private void LookAtExample()
        {
            m_objectTransform.LookAt(m_target, transform.up);
        }
        /// <summary>
        /// Example of Quaternion values and euler angles
        /// </summary>
        private void QuaternionRotationValueExample()
        {
            Debug.Log("Quaternion values: " + transform.rotation);
            Debug.Log("Euler angles values: " + transform.rotation.eulerAngles);
        }
        #endregion

        private void OnDisable()
        {
            StopAction();
        }
    }
}