using System.Collections.Generic;
using UnityEngine;

namespace Paper.Crafting
{
    public class OrigamiFactory
    {
        private List<OrigamiInstance> m_instances = new();
        private readonly OrigamiData[] m_dataList;
        public OrigamiFactory()
        {
            m_dataList = Resources.LoadAll<OrigamiData>("Origami"); // Path: "Assets/Resources/Data"
            foreach (var data in m_dataList)
            {
                m_instances.Add(new OrigamiInstance(data));
            }
        }
        public List<OrigamiInstance> GetOrigamiInstances => m_instances;
    }
}