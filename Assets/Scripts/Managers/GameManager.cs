using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] public GameObject Player;
    [SerializeField] private List<GameObject> m_visitors;
    [SerializeField] private List<Transform> m_cameraPoints;
    [SerializeField] private List<GameObject> m_sittingVisitors;
    [SerializeField] private Transform m_doorLocation;
    [SerializeField] private GameObject m_door;
    [SerializeField] private GameObject m_curtains;

    [SerializeField] private GameObject m_currentVisitor;

    private bool m_isDoorOpen;
    private float m_gameTime;
    private float m_loseCameraDelay;
    private int m_visitorIndex;
    private bool m_visitorEvent;
    private bool m_stopEvents;
    private bool m_loseGame;
    private int m_logs;
    private int m_cameraIndex;

    void Start()
    {
        m_gameTime = 5.0f;
        m_loseCameraDelay = 5.0f;
        m_visitorIndex = 0;
        m_visitorEvent = false;
        m_stopEvents = false;
        m_isDoorOpen = false;
        m_loseGame = false;
        m_currentVisitor = m_visitors[0];
        m_logs = 2;
    }

    // Increment gametime when no events are happening. When an event occurs, go into
    void Update()
    {
        //Debug.Log(m_door.gameObject.GetComponent<DoorHandler>().m_isOpen);
        if (m_loseGame)
        {
            LoseEvent();
            return;
        }
        m_gameTime -= Time.deltaTime;

        if (m_gameTime <= 0.0f && !m_stopEvents) m_currentVisitor.GetComponent<Visitor>().ArriveAtDoor();

        if (m_logs <= 0) m_loseGame = true;
    }

    public void IncrementVisitorIndex()
    {
        if (m_visitors[m_visitorIndex + 1] == null)
        {
            m_stopEvents = true;
            return;
        }

        m_visitorIndex++;
        m_currentVisitor = m_visitors[m_visitorIndex];
        m_gameTime = 5.0f;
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

    public void SetLogs(int _logs)
    {
        m_logs += _logs;
    }
    public void SetDoorOpen(bool _isOpen)
    {
        m_isDoorOpen = _isOpen;
        Debug.Log(m_isDoorOpen);
    }

    private void LoseEvent()
    {
        Player.GetComponentInChildren<PlayerCamera>().lockCamera = true;
        Player.GetComponent<PlayerController>().lockMovement = true;
        Player.GetComponentInChildren<Camera>().transform.position = m_cameraPoints[m_cameraIndex].position;
        Player.GetComponentInChildren<Camera>().transform.rotation = m_cameraPoints[m_cameraIndex].rotation;

        while (m_loseCameraDelay > 0.0f && m_cameraIndex < 3)
        {
            m_loseCameraDelay -= Time.deltaTime;
            if (m_loseCameraDelay <= 0.0f && m_cameraIndex < 3)
            {
                m_cameraIndex++;
                m_loseCameraDelay = 5.0f;
            }
        }
    }
}