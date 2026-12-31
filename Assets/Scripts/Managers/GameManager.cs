using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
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
    [SerializeField] private GameObject m_thermometer;
    [SerializeField] private GameObject m_currentVisitor;
    [SerializeField] private TMP_Text logsText;
    [SerializeField] private Transform winPos;

    private bool m_isDoorOpen;
    private float m_gameTime;
    private float m_loseCameraDelay;
    private int m_visitorIndex;
    private int m_cabinIndex;
    private bool m_visitorEvent;
    private bool m_stopEvents;
    private bool m_loseGame;
    private bool m_winGame;
    private int m_logs;
    private int m_cameraIndex;
    private int m_temperature;

    void Start()
    {
        m_gameTime = 5.0f;
        m_cameraIndex = 0;
        m_cabinIndex = 0;
        m_loseCameraDelay = 0.0f;
        m_temperature = 20;
        m_visitorIndex = 0;
        m_visitorEvent = false;
        m_stopEvents = false;
        m_isDoorOpen = false;
        m_loseGame = false;
        m_currentVisitor = m_visitors[0];
        m_logs = 3;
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
        if (m_winGame)
        {
            WinEvent();
            return;
        }
        m_gameTime -= Time.deltaTime;
        logsText.text = "Logs: " + m_logs;
        if (m_gameTime <= 0.0f && !m_stopEvents) m_currentVisitor.GetComponent<Visitor>().ArriveAtDoor();

        if (m_logs <= 0) m_loseGame = true;
        if (m_temperature <= 0) m_loseGame = true;
    }

    public void IncrementVisitorIndex()
    {
        if (m_visitors[m_visitorIndex + 1] == null)
        {
            m_stopEvents = true;
            m_winGame = true;
            return;
        }

        m_visitorIndex++;
        m_currentVisitor = m_visitors[m_visitorIndex];
        m_gameTime = 30.0f;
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
    public void HandleVisitorEvent(int _index = 0, int _temp = 0)
    {
        if (_index > 0)
        {
            m_sittingVisitors[_index - 1].SetActive(true);
        }
        m_temperature += _temp;
        m_thermometer.GetComponent<Thermometer>().AddTemperature(_temp);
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
        m_loseCameraDelay -= Time.deltaTime;

        if (m_loseCameraDelay <= 0.0f && m_cameraIndex < 3)
        {
            Player.GetComponentInChildren<Camera>().transform.position = m_cameraPoints[m_cameraIndex].position;
            Player.GetComponentInChildren<Camera>().transform.rotation = m_cameraPoints[m_cameraIndex].rotation;
            m_cameraIndex++;
            m_loseCameraDelay = 5.0f;
        }
    }

    private void WinEvent()
    {
        Player.GetComponentInChildren<PlayerCamera>().lockCamera = true;
        Player.GetComponent<PlayerController>().lockMovement = true;

        Player.GetComponentInChildren<Camera>().transform.position = winPos.position;
    }
    
}