using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Settings : MonoBehaviour
{
    InputController m_inputController;
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        m_inputController = GetComponent<InputController>();
    }

    private void Update()
    {
        if (m_inputController.WasInteractPressed)
        {
            
        }
    }

    [ContextMenu("Stop game time")]
    private void StopTime()
    {
        Time.timeScale = 0.0001f;
    }
    [ContextMenu("Continue game time")]
    private void ContinueTime()
    {
        Time.timeScale = 1f;
    }
    
}
