using System;
using System.Collections.Generic;
using UnityEngine;

namespace Paper
{
    public class PaperDataRegistry
    {
        private static PaperDataRegistry m_instance;
        private PaperData[] m_rawPaperData;

        private PaperDataRegistry()
        {
            var dataArray = Resources.LoadAll<PaperData>("Paper"); // Gets data from "Assets/Resources/Paper"
            m_rawPaperData = new PaperData[dataArray.Length];
            foreach (var data in dataArray)
            {
                m_rawPaperData[(int)data.Type] = data;
            }
        }

        public static PaperDataRegistry GetInstance()
        {
            m_instance ??= new PaperDataRegistry();
            return m_instance;
        }
        public PaperData GetPaperData(PaperType type)
        {
            return m_rawPaperData[(int)type];
        }
        public PaperData[] GetAllPaperData()
        {
            return m_rawPaperData;
        }
    }
}