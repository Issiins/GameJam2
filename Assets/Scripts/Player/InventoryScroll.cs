using System;
using Paper.Crafting;
using UnityEngine;

namespace DefaultNamespace
{
    public class InventoryScroll : MonoBehaviour
    {
        private sbyte m_currentIndex;
        InputController m_inputController;
        InventoryController m_inventory;

        private void Awake()
        {
            m_inputController = GetComponent<InputController>();
            m_inventory = GetComponent<InventoryController>();
            GetItem();
        }

        private void Update()
        {
            if(m_inputController.WasScrollForward)
                SelectNextItem();
            else if(m_inputController.WasScrollDown)
                SelectPreviousItem();
        }

        private void SelectNextItem()
        {
            m_currentIndex++;
            if(m_currentIndex > m_inventory.GetCapacity-1) 
                m_currentIndex = 0;
            GetItem();
        }

        private void SelectPreviousItem() {
            m_currentIndex--;
            if(m_currentIndex < 0) 
                m_currentIndex = (sbyte) (m_inventory.GetCapacity-1);
            GetItem();
        }

        private void GetItem()
        {
            var item = m_inventory.GetItem(m_currentIndex);
            string itemName = item == null ? "Empty" : item.data.Title;
            Debug.Log($"Selected {m_currentIndex}, current item {itemName}");
        }
    }
}