using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] public GameObject Player;
    [SerializeField] private List<GameObject> m_visitors;
    [SerializeField] private Transform m_doorLocation;
    [SerializeField] private GameObject m_door;
    [SerializeField] private GameObject m_curtains;

    private float m_gameTime;
    private int m_visitorIndex;
    private bool m_visitorEvent;
    private bool m_stopEvents;
    void Start()
    {
        m_gameTime = 0;
        m_visitorIndex = 0;
        m_visitorEvent = false;
        m_stopEvents = false;
    }

    // Increment gametime when no events are happening. When an event occurs, go into
    void Update()
    {
        m_gameTime += Time.deltaTime;

        if (m_gameTime >= 5.0f && !m_stopEvents)
        {
            if (!m_visitorEvent)
            {
                m_visitorEvent = true;
            }
        }

        while (m_visitorEvent)
        {
            if (m_visitors[m_visitorIndex] != null) m_visitors[m_visitorIndex].GetComponent<Visitor>().ArriveAtDoor();
        }

    }

    public void IncrementVisitorIndex()
    {
        if (m_visitors[m_visitorIndex + 1] == null)
        {
            m_stopEvents = true;
            return;
        }

        m_visitorIndex++;
    }

    public Transform GetDoorLocation()
    {
        return m_doorLocation;
    }

    public GameObject GetDoor()
    {
        return m_door;
    }
    public GameObject GetCurtains()
    {
        return m_curtains;
    }
    public void HandleVisitorEvent()
    {
        m_visitorEvent = false;
        m_gameTime = 0.0f;
    }
}
