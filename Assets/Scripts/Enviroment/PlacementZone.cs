using System;
using UnityEngine;

namespace Enviroment
{
    public class PlacementZone : MonoBehaviour
    {
        [SerializeField] private Transform m_spawnPoint; 
        private MeshRenderer m_renderer;
        public MeshRenderer Renderer => m_renderer;
        public Vector3 spawnPoint => m_spawnPoint.position;

        private void Awake()
        {
            m_renderer = GetComponent<MeshRenderer>();
        }

        public void SetVisible(bool visible)
        {
            if (gameObject.activeSelf == visible) return;
            gameObject.SetActive(visible);
        }
    }
}