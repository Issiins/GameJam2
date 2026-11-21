using UnityEngine;

namespace GameManagement
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager instance;
        [SerializeField] private AudioSource m_soundManagerObject;
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject); return;
            }
            instance = this;
        }

        public void PlaySound(AudioClip[] audioClips, Transform spawnTransform, float volume)
        {
            int randomIdx = Random.Range(0, audioClips.Length-1); // Select SFX on random
            AudioSource audioSource = Instantiate(m_soundManagerObject, spawnTransform.position, Quaternion.identity);
            audioSource.clip = audioClips[randomIdx];
            audioSource.volume = volume;
            audioSource.Play();
            float clipLength = audioSource.clip.length;
            Destroy(audioSource.gameObject, clipLength);
        }
    }
}