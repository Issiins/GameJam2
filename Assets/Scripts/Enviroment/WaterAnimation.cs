using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Enviroment
{
    public class WaterAnimation : MonoBehaviour
    {
        [SerializeField] private float m_delayTime = 1.5f;
        [SerializeField] private Vector2 m_rangeOffset;
        [SerializeField] private Material m_waterMaterial;
        private float m_xOffset;
        private float m_yOffset;
        private void Start()
        {
            m_xOffset = m_waterMaterial.mainTextureOffset.x;
            m_yOffset = m_waterMaterial.mainTextureOffset.y;
            InvokeRepeating(nameof(ChangeOffset), 0f, m_delayTime);
        }

        private void ChangeOffset()
        {
            var xOffsetRandom = Random.Range(m_rangeOffset.x, m_rangeOffset.y);
            var yOffsetRandom = Random.Range(m_rangeOffset.x, m_rangeOffset.y);
            m_xOffset += xOffsetRandom;
            m_yOffset += yOffsetRandom;
            m_waterMaterial.mainTextureOffset = new Vector2(m_xOffset, m_yOffset);
        }
    }
}