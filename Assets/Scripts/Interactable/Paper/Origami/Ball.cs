using System;
using UnityEngine;

namespace Paper.Origami
{
    [RequireComponent(typeof(Rigidbody), typeof(Collider), typeof(MeshRenderer))]
    public class Ball : MonoBehaviour, IOrigami
    {
        [SerializeField] private PaperData m_paperData;
        private MeshRenderer m_meshRenderer;
        public PaperData paperData =>  m_paperData;

        private void Awake()
        {
            m_meshRenderer = GetComponent<MeshRenderer>();
            SetPaperData(paperData);
        }

        public void SetPaperData(PaperData paperData)
        {
            m_paperData = paperData;
            m_meshRenderer.sharedMaterial = paperData.Material;
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.mass = paperData.Mass;
        }
    }
}