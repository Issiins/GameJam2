using UnityEngine;
using UnityEngine.UI;

namespace GameManagement
{
    public class SettingsMenu : MonoBehaviour
    {
        [SerializeField] private Slider m_sensitivitySlider;
        private void Start()
        {
            m_sensitivitySlider.SetValueWithoutNotify(GameSettings.Sensitivity);
            m_sensitivitySlider.onValueChanged.AddListener(value => GameSettings.Sensitivity = value);
        }
        private void OnDisable() => GameSettings.Save();
    }
}