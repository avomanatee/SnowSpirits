using UnityEngine;

public class DoorHandler : MonoBehaviour
{
    [SerializeField] private Animator m_animator;
    [SerializeField] private GameObject m_gameManager;
    [SerializeField] public bool m_isOpen;
    [SerializeField] private float m_interactCooldown;
    private void Start()
    {
        m_isOpen = false;
        m_interactCooldown = 0.5f;
    }

    private void Update()
    {
        if (m_interactCooldown > 0.0f)
        {
            m_interactCooldown -= Time.deltaTime;
        }

        if (m_isOpen && m_interactCooldown <= 0.0f)
        {
            m_isOpen = false;
            m_animator.SetBool("IsOpen", false);
            UpdateCooldown();
        }
    }
    public void Interact()
    {
        // Simple open close check for door animation controller. Check if true/false, set the bool and set the animator bool.

        if (m_interactCooldown > 0.0f) return; // Return if interactable is on cooldown.
        if (!m_isOpen)
        {
            m_isOpen = true;
            m_animator.SetBool("IsOpen", true);
            UpdateCooldown();
        }
        else
        {
            m_isOpen = false;
            m_animator.SetBool("IsOpen", false);
            UpdateCooldown();
        }
        m_gameManager.GetComponent<GameManager>().SetDoorOpen(m_isOpen);
    }

    public bool IsOpen()
    {
        return m_isOpen;
    }
    private void UpdateCooldown()
    {
        m_interactCooldown = 0.5f;
    }
}
