using System;
using UnityEngine;

namespace Paper.Origami
{
    [RequireComponent(typeof(Rigidbody), typeof(Collider), typeof(MeshRenderer))]
    public class Ball : MonoBehaviour, IOrigami
    {
        [SerializeField] private BoxCollider m_pickingRangeCollider;
        private PaperData m_paperData;
        private MeshRenderer m_meshRenderer;
        public PaperData paperData =>  m_paperData;
        public BoxCollider PickingCollider => m_pickingRangeCollider;
        public byte PaperAmount { get; set; }
        public PaperType PaperType => m_paperData.Type;

        private void Awake()
        {
            m_meshRenderer = GetComponent<MeshRenderer>();
        }

        public void SetPaperData(PaperData newPaperData,  byte paperAmount)
        {
            PaperAmount = paperAmount;
            m_paperData = newPaperData;
            m_meshRenderer.sharedMaterial = m_paperData.Material;
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.mass = paperData.Mass;
        }

        public void PickUp()
        {
            Destroy(gameObject);
        }
    }
}