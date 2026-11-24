using System;
using GameManagement;
using UnityEngine;

public class LevelFinisher : MonoBehaviour
{
    [SerializeField] private GameObject m_levelFinishUI;
    [SerializeField] private InputController m_inputController;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Player")) return;
        if(m_levelFinishUI == null) return;
        SetState();
    }

    private void SetState()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
        Time.timeScale = 0;
        m_inputController.DisableAllInputs();
        m_levelFinishUI.SetActive(true);
    }
}
