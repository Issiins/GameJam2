using System.Collections.Generic;
using UnityEngine;

namespace Paper.Crafting
{
    public class OrigamiContainer
    {
        private List<OrigamiInstance> m_origamiInstances = new();
        public List<OrigamiInstance> OrigamiInstances =>  m_origamiInstances;
        public OrigamiContainer()
        {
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
            return true;
        }
    }
}