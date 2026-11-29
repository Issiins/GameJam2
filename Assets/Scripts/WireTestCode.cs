using System;
using UnityEngine;

namespace DefaultNamespace
{
    public class WireTestCode : MonoBehaviour
    {
        [SerializeField] GameObject m_wireGameObject;
        [SerializeField] private Transform m_RaycastShootingOrigin;
        [SerializeField] private float m_raycastDistance = 2f;
        private MeshRenderer meshRenderer;
        Transform m_wireTransform;

        private void Awake()
        {
            m_wireTransform = m_wireGameObject.transform;
            meshRenderer = m_wireGameObject.GetComponentInChildren<MeshRenderer>();
        }

        private void Update()
        {
            var didHit = Physics.Raycast(m_RaycastShootingOrigin.position, m_RaycastShootingOrigin.forward, out RaycastHit hit, m_raycastDistance);
            meshRenderer.gameObject.SetActive(didHit);
            if(!didHit) return;
            var direction = hit.point - m_wireGameObject.transform.position;
            m_wireGameObject.transform.rotation = Quaternion.LookRotation(direction);
            float distance = direction.magnitude;
            var scale = meshRenderer.transform.localScale;
            scale.z = distance * 10f;
            meshRenderer.transform.localScale = scale;
            var position = (m_wireTransform.transform.position + hit.point) * 0.5f;
            meshRenderer.transform.position = position;
        }
    }
}