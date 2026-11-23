
using GameManagement;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] AudioClip[] m_openSounds;
    private static readonly int k_openDoor = Animator.StringToHash("OpenDoor");
    private Animator m_doorAnimator;
    private bool m_opened;
    void Awake()
    {
        m_doorAnimator = GetComponent<Animator>();
    }
    public void OpenDoor()
    {
        if (m_opened) return;
        m_opened = true;
        m_doorAnimator.SetBool(k_openDoor, m_opened);
        SoundManager.instance.PlaySound(m_openSounds, transform, 0.5f);
    }
    public void CloseDoor()
    {
        if (!m_opened) return;
        m_opened = false;
        m_doorAnimator.SetBool(k_openDoor, m_opened);
        SoundManager.instance.PlaySound(m_openSounds, transform, 0.5f);
    }
    
}
