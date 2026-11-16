using System;
using System.Collections.Generic;
using UnityEngine;

namespace Paper
{
    public enum PaperType {White, Black, Blue}
    public class PaperCounter : MonoBehaviour
    {
        private readonly Dictionary<PaperType, byte> m_paperCounts = new(); 
        public event Action<PaperType, byte> CountChanged; // For future UI implementation 
        public byte Get(PaperType paperType) => m_paperCounts.GetValueOrDefault(paperType);
        public void Add(PaperType paperType, byte amount = 1)
        {
            m_paperCounts[paperType] = (byte)(Get(paperType) + amount);
            Debug.Log($"Added {amount} paper counter to {paperType}, current count: {m_paperCounts[paperType]}");
            CountChanged?.Invoke(paperType, m_paperCounts[paperType]);
        }

        public bool TrySpend(PaperType paperType, byte amount = 1)
        {
            if(Get(paperType) < amount) return false;
            m_paperCounts[paperType] -= amount;
            CountChanged?.Invoke(paperType, m_paperCounts[paperType]);
            return true;
        }
    }
}