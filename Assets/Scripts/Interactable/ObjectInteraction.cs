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

        private void Awake()
        {
            origin = transform.parent;
        }

        private void Update()
        {
            var hit = Physics.Raycast(origin.position, origin.forward, out RaycastHit hitInfo, m_shootingDistance,m_interactableLayerMask);
            Debug.DrawRay(origin.position, origin.forward*m_shootingDistance,hit ?  Color.green : Color.red, 5f);
            if(!hit) return;
            if (!m_inputController.WasInteractPressed)
            {
                Debug.Log("Object got hit but not interacted");
                return;
            }
            if (!hitInfo.collider.TryGetComponent(out IPickable pickable))
            {
                Debug.Log("Failed to get interface component");
                return;
            }
            m_paperCounter.Add(pickable.PaperType, pickable.PaperAmount);
            pickable.PickUp();
        }
    }
}