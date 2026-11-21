using System;
using UnityEngine;

namespace Paper
{
    public class Paper : MonoBehaviour, IPickable, IPaper
    {
        [SerializeField] private PaperData m_paperData;
        [SerializeField] private BoxCollider m_pickingRangeCollider;
        public BoxCollider PickingCollider => m_pickingRangeCollider;
        private MeshRenderer m_meshRenderer;
        public MeshRenderer ObjectRenderer => m_meshRenderer;
        public byte PaperAmount { get; set; } = 1;
        public PaperType PaperType => m_paperData.Type;
        public float Mass => m_paperData.Mass;
        public bool IsBreakable =>  m_paperData.IsBreakable;
        public bool IsFloating =>  m_paperData.IsFloating;
        private static int s_pickableLayer = -1;
        private void Awake()
        {
            if (s_pickableLayer < 0)
                s_pickableLayer = LayerMask.NameToLayer("Pickable Object");
            m_meshRenderer = GetComponentInChildren<MeshRenderer>();
            gameObject.layer = s_pickableLayer;
            m_meshRenderer.sharedMaterial = m_paperData.Material;
        }
        public void PickUp()
        {
            Destroy(gameObject);
        }
    }
}