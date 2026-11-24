using System;
using GameManagement;
using UnityEngine;

namespace DefaultNamespace
{
    public class LookAround : MonoBehaviour
    {
        [SerializeField ]private InputController m_input;
        [SerializeField] private float m_sensitivity;
        [SerializeField] private float m_verticalLimit;
        [SerializeField] private Transform m_target;
        private float m_settingsSensitivity = 1f; 
        private float m_horizontalRotation;
        private float m_verticalRotation;

        private void Awake()
        {
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            UnityEngine.Cursor.visible = false;
        }
        private void Update()
        {
            CalculateRotation();
            m_target.rotation = Quaternion.Euler(0f, m_horizontalRotation, 0f); // Rotates whole body via Y axis
            transform.localRotation = Quaternion.Euler(m_verticalRotation,0f, 0f); // Rotates camera via X axis
        }
        /// <summary>
        /// Adds delta rotation to current rotation and checks the limits
        /// </summary>
        private void CalculateRotation()
        {
            var deltaRotation = m_input.LookDirection * m_sensitivity;
            m_horizontalRotation += deltaRotation.x;
            m_verticalRotation -= deltaRotation.y;
            m_verticalRotation = Mathf.Clamp(m_verticalRotation, min:-m_verticalLimit, max:m_verticalLimit);
        }
    }
}