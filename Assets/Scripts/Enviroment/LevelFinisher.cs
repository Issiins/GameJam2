using System;
using GameManagement;
using UnityEngine;

public class LevelFinisher : MonoBehaviour
{
    [SerializeField] private GameObject m_levelFinishUI;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Player")) return;
        if(m_levelFinishUI == null) return;
        m_levelFinishUI.SetActive(true);
    }
}
