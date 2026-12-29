using UnityEngine;

public class Visitor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameManager m_gameManager;
    [SerializeField] private GameObject m_player;
    [SerializeField] private GameObject m_door;

    [SerializeField] private float m_temperature;
    [SerializeField] private int m_logs;
    [SerializeField] private int m_evilMeter;
    [SerializeField] private bool m_radioGarble;
    [SerializeField] private bool m_isWinterSpirit;
    [SerializeField] private Transform m_cabinLocation;
    [SerializeField] private Transform m_doorLocation;

    private bool waitForPlayer;

    void Start()
    {
        m_gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        //m_player = m_gameManager.Player;
        m_doorLocation = m_gameManager.GetDoorLocation();
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(m_player.transform);
    }

    public void ArriveAtDoor()
    {
        if (waitForPlayer) WaitForAnswer();
        transform.position = m_doorLocation.position;
        waitForPlayer = true;
    }

    public void Reject()
    {
        m_gameManager.IncrementVisitorIndex();
        m_gameManager.HandleVisitorEvent();
        Destroy(gameObject);

    }

    public void Accept()
    {
        transform.position = m_cabinLocation.position;
        m_gameManager.IncrementVisitorIndex();
        m_gameManager.HandleVisitorEvent();
    }

    public void WaitForAnswer()
    {
        if (m_door.GetComponent<DoorHandler>().m_isOpen == true)
        {
            Accept();
        }
    }
}
