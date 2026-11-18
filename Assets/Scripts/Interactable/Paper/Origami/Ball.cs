using System;
using UnityEngine;

namespace Paper.Origami
{
    [RequireComponent(typeof(Rigidbody), typeof(Collider), typeof(MeshRenderer))]
    public class Ball : MonoBehaviour, IOrigami
    {
        private PaperData m_paperData;
        private MeshRenderer m_meshRenderer;
        public PaperData paperData =>  m_paperData;

        private void Awake()
        {
            m_meshRenderer = GetComponent<MeshRenderer>();
        }

        public void SetPaperData(PaperData newPaperData)
        {
            m_paperData = newPaperData;
            m_meshRenderer.sharedMaterial = m_paperData.Material;
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.mass = paperData.Mass;
        }
    }
}