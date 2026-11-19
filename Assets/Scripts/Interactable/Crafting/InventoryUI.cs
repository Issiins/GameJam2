using System;
using DefaultNamespace;
using UnityEngine;

namespace Paper.Crafting
{
    public class InventoryUI : MonoBehaviour
    {
        [SerializeField] private InventoryController m_inventory;
        [SerializeField] private InventoryScroll m_scroll;
        [SerializeField] private InventorySlotUI[] m_slots;

        private void OnEnable()
        {
            m_inventory.onInventoryChanged += Refresh;
            m_scroll.onSelectionChanged += RefreshSelection;
        }

        private void OnDisable()
        {
            m_inventory.onInventoryChanged -= Refresh;
            m_scroll.onSelectionChanged -= RefreshSelection;
        }

        private void Start()
        {
            Refresh();
            RefreshSelection(m_scroll.CurrentIndex);
        }

        private void Refresh()
        {
            for (int i = 0; i < m_slots.Length; i++)
            {
                var item = m_inventory.GetItem(i);
                if (item == null) { m_slots[i].SetEmpty(); continue; }
                var paperIconColor = PaperDataRegistry.GetInstance().GetPaperData(item.paperType).Material.color;
                m_slots[i].SetItem(item?.data.Icon, paperIconColor);
            }
        }

        private void RefreshSelection(int selectedIndex)
        {
            for (int i = 0; i < m_slots.Length; i++)
                m_slots[i].SetSelected(i == selectedIndex);
        }
    }
}