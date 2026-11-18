using System;
using System.Collections.Generic;
using UnityEngine;

namespace Paper.Crafting
{
    public class ContentFiller : MonoBehaviour
    {
        [SerializeField] private GameObject m_panelTemplate;
        [SerializeField] private PaperCounter m_paperCounter;
        [SerializeField] private InventoryController m_inventoryController;
        [SerializeField] private ColorSelector m_colorSelector;
        private List<FoldingContent> content = new();
        private Transform m_contentPosition;
        private OrigamiContainer m_origamiContainer;
        private void Start()
        {
            m_origamiContainer = new OrigamiContainer(m_inventoryController);
            var instances = m_origamiContainer.OrigamiInstances;
            m_contentPosition = gameObject.transform;
            FillContent(instances);
        }

        private void FillContent(List<OrigamiInstance> instances)
        {
            foreach (var instance in instances)
            {
                GameObject origami = Instantiate(m_panelTemplate.gameObject, m_contentPosition, false);
                var origamiUi = origami.GetComponent<FoldingContent>();
                content.Add(origamiUi);
                origamiUi.SetValues(m_paperCounter,m_origamiContainer ,instance, m_colorSelector);
            }
        }
        
    }
    
}