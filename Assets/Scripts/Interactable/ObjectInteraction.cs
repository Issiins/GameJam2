using System;
using UnityEngine;

namespace Paper
{
    public class ObjectInteraction : MonoBehaviour
    {
        Transform origin;
        [SerializeField] float m_shootingDistance;
        [SerializeField] LayerMask m_interactableLayerMask;
        [SerializeField] InputController m_inputController;
        [SerializeField] PaperCounter m_paperCounter;
        [SerializeField] Material m_highlightMaterial;
        private MeshRenderer m_highlightedRenderer;
        private Material m_originalMaterial;
        private void Awake()
        {
            origin = transform.parent;
        }

        private void Update()
        {
            var hit = Physics.Raycast(origin.position, origin.forward, out RaycastHit hitInfo, m_shootingDistance,m_interactableLayerMask);
            if (!hit || !hitInfo.collider.TryGetComponent(out IPickable pickable))
            {
                ClearHighlight();
                return;
            }
            if (hitInfo.collider.TryGetComponent(out MeshRenderer mr))
            {
                SetHighlight(mr);
            }
            if (!m_inputController.WasInteractPressed) return;
            ClearHighlight();
            m_paperCounter.Add(pickable.PaperType, pickable.PaperAmount);
            pickable.PickUp();
        }
        private void SetHighlight(MeshRenderer mr)
        {
            if (mr == m_highlightedRenderer) return;
            ClearHighlight();
            m_highlightedRenderer = mr;
            m_originalMaterial = mr.sharedMaterial;
            mr.sharedMaterial = m_highlightMaterial;
        }

        private void ClearHighlight()
        {
            if (m_highlightedRenderer != null)
            {
                m_highlightedRenderer.sharedMaterial = m_originalMaterial;
            }
            m_highlightedRenderer = null;
            m_originalMaterial = null;
        }

        private void OnDisable()
        {
            ClearHighlight();
        }
    }
}