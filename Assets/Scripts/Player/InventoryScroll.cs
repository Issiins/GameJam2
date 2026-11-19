using System;
using Paper;
using Paper.Crafting;
using UnityEditor;
using UnityEngine;

namespace DefaultNamespace
{
    public class InventoryScroll : MonoBehaviour
    {
        private sbyte m_currentIndex;
        InputController m_inputController;
        InventoryController m_inventory;
        public event Action<int> onSelectionChanged;
        public int CurrentIndex => m_currentIndex;

        private void Awake()
        {
            m_inputController = GetComponent<InputController>();
            m_inventory = GetComponent<InventoryController>();
        }

        private void Update()
        {
            if(m_inputController.WasScrollForward)
                SelectNextItem();
            else if(m_inputController.WasScrollDown)
                SelectPreviousItem();
            if(m_inputController.WasSpawnPressed)
                SpawnItem();
        }

        private void SelectNextItem()
        {
            m_currentIndex++;
            if(m_currentIndex > m_inventory.GetCapacity-1) 
                m_currentIndex = 0;
            onSelectionChanged?.Invoke(m_currentIndex);
        }

        private void SelectPreviousItem() {
            m_currentIndex--;
            if(m_currentIndex < 0) 
                m_currentIndex = (sbyte) (m_inventory.GetCapacity-1);
            onSelectionChanged?.Invoke(m_currentIndex);
        }
        private bool SpawnItem()
        {
            var item = m_inventory.GetItem(m_currentIndex);
            if(item == null) return false;
            var spawningPos = new Vector3(
                transform.position.x, transform.position.y + 5f, transform.position.z);
            var origamiObject = Instantiate(item.data.CraftableObject, spawningPos, 
                item.data.CraftableObject.transform.rotation, transform.parent);
            var paperData = PaperDataRegistry.GetInstance().GetPaperData(item.paperType);
            origamiObject.GetComponent<IOrigami>().SetPaperData(paperData, (byte) item.data.Price);
            m_inventory.RemoveItem(m_currentIndex);
            return true;
        }
    }
}