using System;
using UnityEngine;

namespace Paper
{
    public class Paper : MonoBehaviour, IPickable, IPaper
    {
        [SerializeField] private PaperData m_paperData;
        public PaperType PaperType => m_paperData.Type;
        public float Mass => m_paperData.Mass;
        public bool IsBreakable =>  m_paperData.IsBreakable;
        public bool IsFloating =>  m_paperData.IsFloating;
                
        public void PickUp()
        {
            Destroy(gameObject);
        }
    }
}