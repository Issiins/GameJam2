using System;
using GameManagement;
using Paper;
using Paper.Crafting;
using UnityEditor;
using UnityEngine;

namespace DefaultNamespace
{
    public class InventoryScroll : MonoBehaviour
    {
        [SerializeField] private AudioClip[] m_audioClips;
        private sbyte m_currentIndex;
        InputController m_inputController;
        InventoryController m_inventory;
        public event Action<int> onSelectionChanged;
        public int CurrentIndex => m_currentIndex;
        public OrigamiInstance CurrentItem => m_inventory.GetItem(m_currentIndex);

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
        }

        private void SelectNextItem()
        {
            m_currentIndex++;
            SoundManager.instance.PlaySound(m_audioClips, transform, 1f);
            if(m_currentIndex > m_inventory.GetCapacity-1) 
                m_currentIndex = 0;
            onSelectionChanged?.Invoke(m_currentIndex);
        }

        private void SelectPreviousItem() {
            m_currentIndex--;
            SoundManager.instance.PlaySound(m_audioClips, transform, 1f);
            if(m_currentIndex < 0) 
                m_currentIndex = (sbyte) (m_inventory.GetCapacity-1);
            onSelectionChanged?.Invoke(m_currentIndex);
        }
        public bool PlaceCurrentItem(Transform spawnPoint)
        {
            var item = CurrentItem;
            if(item == null) return false;
            var prefab = item.data.CraftableObject;
            Quaternion yaw = Quaternion.Euler(0f, spawnPoint.eulerAngles.y, 0f);
            Quaternion rotation = yaw * prefab.transform.rotation;
            var origamiObject = Instantiate(prefab, spawnPoint.position, rotation, transform.parent);
            var paperData = PaperDataRegistry.GetInstance().GetPaperData(item.paperType);
            if (origamiObject.TryGetComponent(out IOrigami origami))
                origami.SetPaperData(paperData, (byte)item.data.Price);
            m_inventory.RemoveItem(m_currentIndex);
            return true;
        }
    }
}