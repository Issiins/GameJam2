using System;
using UnityEngine;

namespace Paper.Origami
{
    public class Plane  : MonoBehaviour, IOrigami
    {
        [SerializeField] private BoxCollider m_pickingRangeCollider;
        [SerializeField] private PaperData m_debugPaperData;
        [SerializeField] private float m_baseLinearDamping;

        [Header("Gliding properties")] 
        [SerializeField] private float m_glideSpeed;
        [SerializeField] private float m_sinkSpeed;
        [SerializeField] private float m_maxGlideMass;
        private PaperCounter m_paperCounter;
        private PaperData m_paperData;
        private MeshRenderer m_meshRenderer;
        private Collider m_objectCollider;
        private Rigidbody m_rigidbody;
        private bool m_isGliding;
        private Vector3 m_glideVelocity;
        private IOrigami origamiImplementation;
        private IOrigami origamiImplementation1;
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
        }

        private void FixedUpdate()
        {
            if (!m_isGliding) return;

            m_rigidbody.linearVelocity = m_glideVelocity;
            m_rigidbody.MoveRotation(Quaternion.LookRotation(m_glideVelocity));
        }
        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.layer == LayerMask.NameToLayer("Water") && paperData.IsBreakable)
            {
                m_paperCounter.Add(PaperType, PaperAmount);
                PickUp();
            }
            StopGliding();
        }
        
        public void PickUp()
        {
            Removed?.Invoke(m_objectCollider);
            Destroy(gameObject);
        }
        public void SetPaperData(PaperData newPaperData, byte paperAmount)
        {
            m_paperData = newPaperData;
            PaperAmount = paperAmount;
            m_meshRenderer.sharedMaterial = newPaperData.Material;
            SetRigidbodyProperties(newPaperData);
        }

        private void SetRigidbodyProperties(PaperData data)
        {
            m_rigidbody.mass = data.Mass;
            ApplyGlidingMovement(data);
        }
        /// <summary>
        /// Stops the plane gliding when it collides with an object
        /// </summary>
        private void StopGliding()
        {
            m_isGliding = false;
            m_rigidbody.useGravity = true;
        }
        /// <summary>
        /// Applies object with constant forwards and downwards velocity, and starts gliding immediately.
        /// Does not glide if mass is above flying limit
        /// </summary>
        /// <param name="data">data of paper properties</param>
        private void ApplyGlidingMovement(PaperData data)
        {
            if (data.Mass > m_maxGlideMass)
            {
                m_isGliding = false;
                m_rigidbody.useGravity = true;
                return;
            }
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized; // Removes Y vector value
            var forwardMotion = forward * m_glideSpeed;
            var downMotion = Vector3.down * (m_sinkSpeed * data.Mass);
            m_glideVelocity = forwardMotion + downMotion;
            m_isGliding = true;
            m_rigidbody.useGravity = false;
            m_rigidbody.linearVelocity = m_glideVelocity;
        }
    }
}