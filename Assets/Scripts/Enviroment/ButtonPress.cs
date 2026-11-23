using System.Collections.Generic;
using GameManagement;
using Paper;
using UnityEngine;
using UnityEngine.Events;

public class ButtonPress : MonoBehaviour
{
    [SerializeField] AudioClip[] m_pickUpSounds;
    [SerializeField] private float m_lowerDistance;
    [SerializeField] private float m_speed;
    [SerializeField] private float m_massToActivate;
    [Header("Events when triggered")]
    [SerializeField] private UnityEvent m_onEnter;
    [SerializeField] private UnityEvent m_onExit;
    private readonly List<Collider> m_inside = new();
    private Transform m_target;
    private Vector3 m_upPosition;
    private Vector3 m_downPosition;
    private bool m_isTriggered;

    private void Awake()
    {
        m_target = transform.parent;
        m_upPosition = m_target.position;
        m_downPosition = m_upPosition + Vector3.down * m_lowerDistance;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;
        if (m_inside.Contains(other)) return;

        m_inside.Add(other);

        var origami = other.GetComponent<IOrigami>();
        if (origami != null) origami.Removed += Remove;

        Evaluate();
    }

    private void OnTriggerExit(Collider other)
    {
        Remove(other);
    }
    
    private void Remove(Collider other)
    {
        if (!m_inside.Remove(other)) return;

        var origami = other.GetComponent<IOrigami>();
        if (origami != null) origami.Removed -= Remove; 

        Evaluate();
    }
    /// <summary>
    /// Checks if button should be triggered or untriggered
    /// </summary>
    private void Evaluate()
    {
        float mass = 0f;
        bool isPlayer = false;
        foreach (var col in m_inside)
        {
            if (col.CompareTag("Player")) isPlayer = true;
            if (col.attachedRigidbody != null) mass += col.attachedRigidbody.mass;
        }

        bool shouldBePressed = isPlayer || (mass > 0f && mass >= m_massToActivate);
        if (shouldBePressed == m_isTriggered) return;
        m_isTriggered = shouldBePressed;
        if (m_isTriggered) m_onEnter?.Invoke();
        else m_onExit?.Invoke();
        SoundManager.instance.PlaySound(m_pickUpSounds, transform, 0.5f);
    }

    private void Update()
    {
        if (m_inside.RemoveAll(c => c == null || !c.gameObject.activeInHierarchy) > 0)
            Evaluate();

        Vector3 goal = m_isTriggered ? m_downPosition : m_upPosition;
        m_target.position = Vector3.MoveTowards(m_target.position, goal, m_speed * Time.deltaTime);
    }
}