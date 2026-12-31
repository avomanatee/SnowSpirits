using UnityEngine;

public class Visitor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject m_gameManager;
    [SerializeField] private GameObject m_player;
    [SerializeField] private GameObject m_door;

    [SerializeField] private float m_temperature;
    [SerializeField] private int m_logs;
    [SerializeField] private int m_evilMeter;
    [SerializeField] private int m_sittingIndex;
    [SerializeField] private bool m_radioGarble;
    [SerializeField] private bool m_isWinterSpirit;
    [SerializeField] private Transform m_doorLocation;
    public Transform m_visitorCabinLocation;
    public Transform m_notHerePoint;
    private float m_doorWaitTime;
    public enum VisitorStates
    {
        NotHere,
        AtDoor,
        InHouse
    }

    public VisitorStates visitorState;
    private bool waitForPlayer;

    void Start()
    {
        visitorState = VisitorStates.NotHere;
        m_doorWaitTime = 10.0f;
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(m_player.transform);
    }

    public void ArriveAtDoor()
    {
        visitorState = VisitorStates.AtDoor;
        if (waitForPlayer)
        {
            WaitForAnswer();
            return;
        }
        m_door.GetComponent<AudioSource>().Play();
        transform.position = m_doorLocation.position;
        waitForPlayer = true;
    }

    public void Reject()
    {
        transform.position = m_notHerePoint.position;
        m_gameManager.GetComponent<GameManager>().IncrementVisitorIndex();
        m_gameManager.GetComponent<GameManager>().HandleVisitorEvent();
        visitorState = VisitorStates.NotHere;
    }

    public void Accept()
    {
        transform.position = m_notHerePoint.position;
        m_gameManager.GetComponent<GameManager>().SetLogs(m_logs);
        m_gameManager.GetComponent<GameManager>().HandleVisitorEvent(m_sittingIndex);
        m_gameManager.GetComponent<GameManager>().IncrementVisitorIndex();
        visitorState = VisitorStates.InHouse;
    }

    public void WaitForAnswer()
    {
        m_doorWaitTime -= Time.deltaTime;
        Debug.Log("IM WAITING>>>");
        if (m_door.GetComponent<DoorHandler>().m_isOpen == true)
        {
            Accept();
        }
        if (m_doorWaitTime < 0) Reject();
    }
}
