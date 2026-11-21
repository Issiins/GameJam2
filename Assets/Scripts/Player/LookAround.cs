using System;
using GameManagement;
using UnityEngine;

namespace DefaultNamespace
{
    public class LookAround : MonoBehaviour
    {
        private InputController m_input;
        [SerializeField] private float m_sensitivity;
        [SerializeField] private float m_verticalLimit;
        private float m_settingsSensitivity = 1f; 
        private float m_horizontalRotation;
        private float m_verticalRotation;
        private Transform m_parentTransform;

        private void Awake()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            m_input = GetComponentInParent<InputController>();
            m_parentTransform = transform.parent;
        }
        private void OnEnable()
        {
            m_settingsSensitivity = GameSettings.Sensitivity;
            GameSettings.onChanged += RefreshSensitivity;
        }
        private void OnDisable() => GameSettings.onChanged -= RefreshSensitivity;
        private void RefreshSensitivity() => m_settingsSensitivity = GameSettings.Sensitivity;

        private void Update()
        {
            CalculateRotation();
            m_parentTransform.rotation = Quaternion.Euler(0f, m_horizontalRotation, 0f); // Rotates whole body via Y axis
            transform.localRotation = Quaternion.Euler(m_verticalRotation,0f, 0f); // Rotates camera via X axis
        }
        /// <summary>
        /// Adds delta rotation to current rotation and checks the limits
        /// </summary>
        private void CalculateRotation()
        {
            var deltaRotation = m_input.LookDirection * (m_sensitivity*m_settingsSensitivity);
            m_horizontalRotation += deltaRotation.x;
            m_verticalRotation -= deltaRotation.y;
            m_verticalRotation = Mathf.Clamp(m_verticalRotation, min:-m_verticalLimit, max:m_verticalLimit);
        }
    }
}