using UnityEngine;

namespace GameManagement
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager instance;
        [SerializeField] private AudioSource m_soundManagerObject;
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
        }

        public void PlaySound(AudioClip[] audioClip, Transform spawnTransform, float volume)
        {
            int randomIdx = Random.Range(0, audioClip.Length-1);
            AudioSource audioSource = Instantiate(m_soundManagerObject, spawnTransform.position, Quaternion.identity);
            audioSource.clip = audioClip[randomIdx];
            audioSource.volume = volume;
            audioSource.Play();
            float clipLength = audioSource.clip.length;
            Destroy(audioSource.gameObject, clipLength);
        }
    }
}