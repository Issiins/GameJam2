using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DefaultNamespace
{
    // TODO Add simple acceleration
    public class MovementController : MonoBehaviour
    {
        private InputController m_input;
        private Vector2 m_currentDirection;
        private Vector3 m_horizontalMotion; 
        private Vector3 m_velocity;
        [SerializeField] private float m_speed = 5f;
        [SerializeField] private float m_gravity = -9.81f;
        [SerializeField] private float m_jumpVelocity = 6f;
        [SerializeField] Transform m_look;
        private void Awake()
        {
            m_input = GetComponent<InputController>();
        }

        private void Update()
        {
            m_currentDirection = m_input.MovingDirection;
            Vector3 motion = m_look.right * m_currentDirection.x + m_look.forward * m_currentDirection.y;
            var verticalTranslation = Vector3.zero;
            if (m_input.WasScrollDown)
            {
                verticalTranslation = Vector3.down * m_speed;
            }

            if (m_input.WasScrollForward)
            {
                verticalTranslation = Vector3.up *  m_speed;
            }
            var combinedMotion = verticalTranslation + motion;
            transform.Translate(m_speed * Time.deltaTime * combinedMotion, Space.World);
        }
    }
}