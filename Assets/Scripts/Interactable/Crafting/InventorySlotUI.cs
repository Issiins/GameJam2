using UnityEngine;
using UnityEngine.UI;

namespace Paper.Crafting
{
    public class InventorySlotUI : MonoBehaviour
    {
        [SerializeField] private Image m_frameImage;
        [SerializeField] private Image m_itemImage;
        [SerializeField] private Sprite m_defaultFrame;
        [SerializeField] private Sprite m_selectedFrame;

        public void SetSelected(bool selected)
        {
            m_frameImage.sprite = selected ? m_selectedFrame : m_defaultFrame;
        }

        public void SetItem(Sprite icon, Color tint)
        {
            m_itemImage.sprite = icon;
            m_itemImage.color = tint;
            m_itemImage.enabled = icon != null;  
        }
        public void SetEmpty() => m_itemImage.enabled = false;
    }
}