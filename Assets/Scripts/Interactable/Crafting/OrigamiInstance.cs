using System;
using UnityEngine;

namespace Paper.Crafting
{
    [Serializable]
    public class OrigamiInstance
    {
        public OrigamiData data { get; }
        public PaperType paperType { get; private set; }
        public OrigamiInstance(OrigamiData data)
        {
            this.data = data;
        }

        public void SetPaperType(PaperType paperType)
        {
            this.paperType = paperType;
        }
    }
}