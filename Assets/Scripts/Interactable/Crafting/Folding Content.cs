using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Paper.Crafting
{
    public class FoldingContent : MonoBehaviour
    {
        [SerializeField] private Image m_foldingImage;
        [SerializeField] private Image m_paperImage;
        [SerializeField] private TMP_Text m_title;
        [SerializeField] private TMP_Text m_price;
        private PaperType m_currentlySelected;
        private OrigamiInstance m_origamiInstance;
        private Button m_panelButton; 
        private PaperCounter m_paperCounter; 
        private OrigamiContainer m_origamiContainer;
        private ColorSelector m_colorSelector;

        public void SetValues(PaperCounter paperCounter, OrigamiContainer container, OrigamiInstance origami,ColorSelector colorSelector)
        {
            m_colorSelector = colorSelector;
            m_paperCounter = paperCounter;
            m_origamiContainer = container;
            m_origamiInstance = origami;
            if(origami.data.Icon != null) m_foldingImage.sprite = origami.data.Icon;
            m_title.text = origami.data.Title;
            m_price.text = FormatPriceText(origami.data.Price);
            m_panelButton.onClick.AddListener(OnCraftingButtonPressed);
        }
        private static string FormatPriceText(int price)
        {
            StringBuilder sb = new();
            sb.Append(price).Append(" x");
            return sb.ToString();
        }
        
        private void Awake()
        {
            m_panelButton = GetComponent<Button>();
        }

        private void OnCraftingButtonPressed()
        {
            var selectedPaperType = m_colorSelector.GetCurrentPaperType();
            m_origamiInstance.SetPaperType(selectedPaperType);
            m_origamiContainer.TryCraft(m_origamiInstance, m_paperCounter);
        }
    }
}