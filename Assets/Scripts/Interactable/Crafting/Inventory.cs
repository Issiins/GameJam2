using System;
using UnityEngine;

namespace Paper.Crafting
{
    public class InventoryController : MonoBehaviour
    {
        private const int k_inventoryCapacity = 3; 
        [SerializeField] OrigamiInstance[] m_inventory;

        private void Awake()
        {
            m_inventory = new OrigamiInstance[k_inventoryCapacity];
        }

        public bool AddItem(OrigamiInstance item)
        {
            for (int i = 0; i < k_inventoryCapacity; i++)
            {
                if (m_inventory[i] != null) continue;
                m_inventory[i] = item;
                Debug.Log("Added " + item.data.Title + $" to the {i} slot");
                return true;
            }
            return false;
        }

        public bool RemoveItem(int itemSlotIndex)
        {
            if(m_inventory[itemSlotIndex] == null) return false;
            m_inventory[itemSlotIndex] = null;
            return true;
        }
    }
}