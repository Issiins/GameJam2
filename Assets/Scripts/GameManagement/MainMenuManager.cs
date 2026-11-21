using System;
using UnityEngine;

namespace GameManagement
{
    public class MainMenuManager : MonoBehaviour
    {
        [SerializeField] private GameObject m_levelSelectMenu;
        
        private void Start()
        {
            m_levelSelectMenu.SetActive(false);
        }
        public void ChangeLevelSelectMenuStatus()
        {
            m_levelSelectMenu.SetActive(!m_levelSelectMenu.activeSelf);
        }
        public void ExitGame()
        {
            Application.Quit();
        }
    }
}