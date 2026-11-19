using System;
using UnityEngine;

namespace Paper.Crafting
{
    public class InventoryController : MonoBehaviour
    {
        private const byte k_inventoryCapacity = 3;
        public event Action onInventoryChanged;
        OrigamiInstance[] m_inventory;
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
                onInventoryChanged?.Invoke();
                return true;
            }
            return false;
        }

        public bool RemoveItem(int itemSlotIndex)
        {
            if(m_inventory[itemSlotIndex] == null) return false;
            m_inventory[itemSlotIndex] = null;
            onInventoryChanged?.Invoke();
            return true;
        }

        public OrigamiInstance GetItem(int itemSlotIndex)
        {
            return m_inventory[itemSlotIndex];
        }

        public byte GetCapacity => k_inventoryCapacity;
    }
}