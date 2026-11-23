using System;
using DefaultNamespace;
using Enviroment;
using GameManagement;
using UnityEngine;

namespace Paper
{
    public class ObjectInteraction : MonoBehaviour
    {
        Transform m_origin;
        [SerializeField] AudioClip[] m_pickUpSounds;
        [SerializeField] float m_shootingDistance;
        [SerializeField] LayerMask m_interactableLayerMask;
        [SerializeField] LayerMask m_playerLayerMask;
        [SerializeField] private LayerMask m_placementLayerMask;
        [SerializeField] private InventoryScroll m_inventoryScroll;
        [SerializeField] InputController m_inputController;
        [SerializeField] PaperCounter m_paperCounter;
        [SerializeField] Material m_placementHighlightMaterial;
        [SerializeField] Material m_highlightMaterial;
        private PlacementZone[] m_zones;
        private MeshRenderer m_highlightedRenderer;
        private Material m_originalMaterial;
        private void Awake()
        {
            m_origin = transform.parent;
            m_zones = FindObjectsByType<PlacementZone>(FindObjectsInactive.Include);
        }

        private void Update()
        {
            bool holding = m_inventoryScroll.CurrentItem != null;
            SetPlacementHighlight(holding);

            if (holding && HandlePlacement()) return;
            var hit = Physics.Raycast(m_origin.position, m_origin.forward, out RaycastHit hitInfo, m_shootingDistance,m_interactableLayerMask);
            if (!hit || !hitInfo.collider.TryGetComponent(out IPickable pickable) || !IsSomethingInRange(pickable.PickingCollider)) 
            {
                ClearHighlight();
                return;
            }

            SetHighlight(pickable.ObjectRenderer, m_highlightMaterial);
            
            if (!m_inputController.WasInteractPressed) return;
            SoundManager.instance.PlaySound(m_pickUpSounds, transform, 0.7f);
            ClearHighlight();
            m_paperCounter.Add(pickable.PaperType, pickable.PaperAmount);
            pickable.PickUp();
        }
        private void SetHighlight(MeshRenderer mr, Material materialToChange)
        {
            if (mr == m_highlightedRenderer) return;
            ClearHighlight();
            m_highlightedRenderer = mr;
            m_originalMaterial = mr.sharedMaterial;
            mr.sharedMaterial = materialToChange;
        }

        private void SetPlacementHighlight(bool holding)
        {
            foreach (var zone in m_zones) 
                zone.SetVisible(holding);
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

        private bool IsSomethingInRange(BoxCollider collider)
        {
            Transform t = collider.transform;
            Vector3 center = t.TransformPoint(collider.center);
            Vector3 halfExtents = Vector3.Scale(collider.size, t.lossyScale) * 0.5f;
            return Physics.CheckBox(center, halfExtents, t.rotation, m_playerLayerMask, QueryTriggerInteraction.Ignore);
        }
        private bool HandlePlacement()
        {
            if (!Physics.Raycast(m_origin.position, m_origin.forward, out RaycastHit hitInfo, m_shootingDistance,
                    m_placementLayerMask, QueryTriggerInteraction.Collide))
                return false;

            var zone = hitInfo.collider.GetComponent<PlacementZone>();
            if (zone == null || !IsSomethingInRange(zone.Range)) return false;
            SetHighlight(zone.Renderer, m_placementHighlightMaterial);
            if (!m_inputController.WasInteractPressed) return true;
            ClearHighlight();
            m_inventoryScroll.PlaceCurrentItem(zone.spawnPoint);
            return true;
        }
        private void OnDisable()
        {
            ClearHighlight();
        }
    }
}