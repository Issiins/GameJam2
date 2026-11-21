using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace GameManagement
{
    public class AudioMixerManager : MonoBehaviour
    {
        [SerializeField] private float m_soundInterpolation = 20f;
        [SerializeField] private AudioMixer m_audioMixer;
        [SerializeField] private Slider m_volumeSlider;
        private void Start()
        {
            float saved = GameSettings.Volume;
            if (m_volumeSlider != null)
                m_volumeSlider.SetValueWithoutNotify(saved);
            Apply(saved);
        }
        public void SetAudioMixerVolume(float volume)
        {
            GameSettings.Volume = volume;
            Apply(volume);
        }

        private void Apply(float volume)
        {
            m_audioMixer.SetFloat("MasterVolume",
                Mathf.Log10(volume) * m_soundInterpolation);
        }
    }
}