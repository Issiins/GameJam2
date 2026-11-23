using System;
using System.Text;
using GameManagement;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Paper.Crafting
{
    public class FoldingContent : MonoBehaviour
    {
        [SerializeField] private AudioClip[] m_foldingSounds;
        [SerializeField] private Image m_foldingImage;
        [SerializeField] private Image m_paperImage;
        [SerializeField] private TMP_Text m_title;
        [SerializeField] private TMP_Text m_price;
        private PaperType m_currentlySelected;
        private OrigamiData m_origamiData;
        private Button m_panelButton; 
        private PaperCounter m_paperCounter; 
        private OrigamiContainer m_origamiContainer;
        private ColorSelector m_colorSelector;

        public void SetValues(PaperCounter paperCounter, OrigamiContainer container, OrigamiInstance origami,ColorSelector colorSelector)
        {
            m_colorSelector = colorSelector;
            m_paperCounter = paperCounter;
            m_origamiContainer = container;
            m_origamiData = origami.data;
            if(origami.data.Icon != null) m_foldingImage.sprite = origami.data.Icon;
            m_title.text = origami.data.Title;
            m_price.text = FormatPriceText(origami.data.Price);
            m_panelButton.onClick.AddListener(OnCraftingButtonPressed);
            m_colorSelector.onPaperTypeChanged += UpdatePaperColor;
            UpdatePaperColor(m_colorSelector.GetCurrentPaperType());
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
            var item = new OrigamiInstance(m_origamiData); 
            var selectedPaperType = m_colorSelector.GetCurrentPaperType();
            item.SetPaperType(selectedPaperType);
            var success = m_origamiContainer.TryCraft(item, m_paperCounter);
            if (success)
            {
                SoundManager.instance.PlaySound(m_foldingSounds, m_paperCounter.transform, 0.7f);
            }
        }
        
        private void OnDestroy()
        {
            if (m_colorSelector != null)
                m_colorSelector.onPaperTypeChanged -= UpdatePaperColor;
        }
        private void UpdatePaperColor(PaperType type)
        {
            m_paperImage.color = PaperDataRegistry.GetInstance().GetPaperData(type).Material.color;
        }
    }
}