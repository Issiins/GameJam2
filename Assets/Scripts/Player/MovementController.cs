using System;
using UnityEngine;

namespace DefaultNamespace
{
    // TODO Add simple acceleration
    public class MovementController : MonoBehaviour
    {
        private InputController m_input;
        private CharacterController m_characterController;
        private Vector2 m_currentDirection;
        private Vector3 m_horizontalMotion; 
        private Vector3 m_velocity;
        [SerializeField] private float m_speed = 5f;
        [SerializeField] private float m_gravity = -9.81f;
        private void Awake()
        {
            m_input = GetComponent<InputController>();
            m_characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            // Gravity
            if (m_characterController.isGrounded && m_velocity.y < 0)
            {
                m_velocity.y = -2f;
            }
            m_velocity.y += m_gravity * Time.deltaTime;
            // Horizontal motion 
            m_currentDirection = m_input.MovingDirection;
            m_horizontalMotion = (transform.right * m_currentDirection.x + transform.forward * m_currentDirection.y) * m_speed;
            m_velocity.x = m_horizontalMotion.x;
            m_velocity.z = m_horizontalMotion.z;
            
            // Apply velocity to the controllable character
            m_characterController.Move(m_velocity*Time.deltaTime);
        }
    }
}