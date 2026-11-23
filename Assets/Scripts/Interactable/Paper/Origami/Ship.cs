using System;
using System.Collections;
using UnityEngine;

namespace Paper.Origami
{
    public class Ship : MonoBehaviour, IOrigami
    {
        [SerializeField] private BoxCollider m_pickingRangeCollider;
        [SerializeField] private LayerMask m_waterLayerMask;

        [Header("Water properties")]
        [SerializeField] private float m_floatSpeed = 1f;
        [SerializeField] private float m_waterLinearDamping = 5f;
        [SerializeField] private float m_breakDelay = 4f;
        [SerializeField] private float m_sunkLifetime = 3f;

        private PaperCounter m_paperCounter;
        private PaperData m_paperData;
        private MeshRenderer m_meshRenderer;
        private Collider m_objectCollider;
        private Rigidbody m_rigidbody;
        private Coroutine m_breakRoutine;
        private float m_baseLinearDamping;
        private bool m_isMoving;
        private Vector3 m_floatVelocity;

        public BoxCollider PickingCollider => m_pickingRangeCollider;
        public MeshRenderer ObjectRenderer => m_meshRenderer;
        public event Action<Collider> Removed;
        public byte PaperAmount { get; set; }
        public PaperType PaperType => m_paperData.Type;
        public PaperData paperData => m_paperData;

        private void Awake()
        {
            m_meshRenderer = GetComponentInChildren<MeshRenderer>();
            m_objectCollider = GetComponent<Collider>();
            m_rigidbody = GetComponent<Rigidbody>();
            m_paperCounter = FindAnyObjectByType<PaperCounter>();
            m_baseLinearDamping = m_rigidbody.linearDamping;
        }
        private void FixedUpdate()
        {
            if (!m_isMoving) return;
            m_rigidbody.linearVelocity = m_floatVelocity;
        }
        public void SetPaperData(PaperData newPaperData, byte paperAmount)
        {
            m_paperData = newPaperData;
            PaperAmount = paperAmount;
            m_meshRenderer.sharedMaterial = newPaperData.Material;
            m_rigidbody.mass = newPaperData.Mass;
        }
        public void DestroyObject()
        {
            m_paperCounter.Add(PaperType, PaperAmount);
            PickUp();
        }
        public void PickUp()
        {
            Removed?.Invoke(m_objectCollider);
            Destroy(gameObject);
        }
        private bool IsWater(Collider other) =>
            (m_waterLayerMask.value & (1 << other.gameObject.layer)) != 0;
        private void OnTriggerEnter(Collider other)
        {
            if (m_paperData == null || !IsWater(other)) return;
            if (m_paperData.IsFloating)
                HoldAfloat();
            if (m_paperData.IsBreakable && m_breakRoutine == null)
                m_breakRoutine = StartCoroutine(BreakRoutine());
        }
        private void OnTriggerExit(Collider other)
        {
            if (!IsWater(other)) return;
            if (m_breakRoutine != null)
            {
                StopCoroutine(m_breakRoutine);
                m_breakRoutine = null;
            }
            Sink();
        }
        private void OnCollisionEnter(Collision collision)
        {
            m_isMoving = false;
            m_rigidbody.linearVelocity = Vector3.zero;
        }
        private void HoldAfloat()
        {
            m_rigidbody.useGravity = false;
            m_rigidbody.angularVelocity = Vector3.zero;
            m_rigidbody.linearDamping = m_waterLinearDamping;
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            m_floatVelocity = forward * m_floatSpeed;
            m_isMoving = true;
        }
        private void Sink()
        {
            m_isMoving = false;
            m_rigidbody.useGravity = true;
            m_rigidbody.linearDamping = m_baseLinearDamping;
        }
        private IEnumerator BreakRoutine()
        {
            yield return new WaitForSeconds(m_breakDelay);
            Sink();
            Destroy(gameObject, m_sunkLifetime);
        }
    }
}