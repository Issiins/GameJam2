using System.Collections.Generic;
using UnityEngine;

namespace Paper.Crafting
{
    public class OrigamiContainer
    {
        private List<OrigamiInstance> m_origamiInstances = new();
        public List<OrigamiInstance> OrigamiInstances =>  m_origamiInstances;
        private InventoryController m_inventoryController;
        public OrigamiContainer(InventoryController inventoryController)
        {
            m_inventoryController = inventoryController;
            OrigamiFactory factory = new OrigamiFactory();
            foreach(var origamiInstance in factory.GetOrigamiInstances)
                m_origamiInstances.Add(origamiInstance);
        }

        public bool TryCraft(OrigamiInstance origamiInstance, PaperCounter paperCounter)
        {
            var success = paperCounter.TrySpend(origamiInstance.paperType, (byte)origamiInstance.data.Price);
            if (!success)
            {
                return false;
            }
            Debug.Log("Crafted" + origamiInstance.data.Title);
            m_inventoryController.AddItem(origamiInstance);
            return true;
        }
    }
}