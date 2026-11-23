using System;
using UnityEngine;
using UnityEngine.UI;

namespace Paper.Crafting
{
    public class ColorSelector : MonoBehaviour
    {
        private PaperType m_currentPaperType = PaperType.White;
        private Button[] m_buttons;
        public event Action<PaperType> onPaperTypeChanged;
        private void Awake()
        {
            m_buttons = GetComponentsInChildren<Button>();
            m_buttons[(int)m_currentPaperType].interactable = false;
        }

        public void SelectPaperType(int paperType)
        {
            m_buttons[(int)m_currentPaperType].interactable = true;
            m_currentPaperType = (PaperType)paperType;
            m_buttons[(int)m_currentPaperType].interactable = false;
            onPaperTypeChanged?.Invoke(m_currentPaperType);
        }
        
        public PaperType GetCurrentPaperType()
        {
            return m_currentPaperType;
        }
    }
}