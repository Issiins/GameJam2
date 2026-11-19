using TMPro;
using UnityEngine;
namespace Paper
{
    public class PaperCountUI : MonoBehaviour
    {
        [SerializeField] private PaperCounter m_counter;
        [SerializeField] private PaperType m_type;
        [SerializeField] private TMP_Text m_text;

        private void OnEnable()
        {
            m_counter.CountChanged += OnCountChanged;
            Refresh(m_counter.Get(m_type));   // initial value
        }

        private void OnDisable() => m_counter.CountChanged -= OnCountChanged;

        private void OnCountChanged(PaperType type, byte count)
        {
            if (type == m_type) Refresh(count);
        }

        private void Refresh(byte count) => m_text.text = count.ToString();
    }
}