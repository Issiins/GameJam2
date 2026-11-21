using UnityEngine;
using UnityEngine.Audio;

namespace GameManagement
{
    public class AudioMixerManager : MonoBehaviour
    {
        [SerializeField] private float m_soundInterpolation = 20f;
        [SerializeField] private AudioMixer m_audioMixer;
        public void SetAudioMixerVolume(float volume)
        {
            m_audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume)*m_soundInterpolation);
        }
    }
}