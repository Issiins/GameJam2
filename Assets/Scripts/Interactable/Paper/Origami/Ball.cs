using System;
using UnityEngine;

namespace Paper.Origami
{
    [RequireComponent(typeof(Rigidbody), typeof(Collider), typeof(MeshRenderer))]
    public class Ball : MonoBehaviour, IOrigami
    {
        [SerializeField] private BoxCollider m_pickingRangeCollider;
        [SerializeField] private PaperData m_debugPaperData;
        [SerializeField] private float m_baseAnglularDamping;
        private PaperCounter m_paperCounter;
        private PaperData m_paperData;
        private MeshRenderer m_meshRenderer;
        private Collider m_objectCollider;
        private Rigidbody m_rigidbody;
        public event Action<Collider> Removed;
        public PaperData paperData =>  m_paperData;
        public BoxCollider PickingCollider => m_pickingRangeCollider;
        public MeshRenderer ObjectRenderer => m_meshRenderer;
        public byte PaperAmount { get; set; }
        public PaperType PaperType => m_paperData.Type;

        private void Awake()
        {
            m_meshRenderer = GetComponent<MeshRenderer>();
            m_objectCollider = GetComponent<Collider>();
            m_rigidbody = GetComponent<Rigidbody>();
            m_paperCounter = FindAnyObjectByType<PaperCounter>();
            if(m_debugPaperData == null) return;
            SetPaperData(m_debugPaperData, 1);
        }

        public void SetPaperData(PaperData newPaperData,  byte paperAmount)
        {
            if(paperData != null) return;
            PaperAmount = paperAmount;
            m_paperData = newPaperData;
            m_meshRenderer.sharedMaterial = newPaperData.Material;
            SetRigidbodyProperties(newPaperData);
        }
        public void DestroyObject()
        {
            m_paperCounter.Add(PaperType, PaperAmount);
            PickUp();
        }
        private void SetRigidbodyProperties(PaperData data)
        {
            m_rigidbody.mass = data.Mass;
            m_rigidbody.angularDamping = m_baseAnglularDamping / data.Mass;
        }
        public void PickUp()
        {
            Removed?.Invoke(m_objectCollider);
            Destroy(gameObject);
        }
    }
}