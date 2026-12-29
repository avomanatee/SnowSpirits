using UnityEngine;

public class Visitor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameManager m_gameManager;
    private GameObject m_player;

    [SerializeField] private float m_temperature;
    [SerializeField] private int m_logs;
    [SerializeField] private int m_evilMeter;
    [SerializeField] private bool m_radioGarble;
    [SerializeField] private bool m_isWinterSpirit;

    [SerializeField] private Vector3 m_cabinLocation;
    [SerializeField] private Vector3 m_doorLocation;

    void Start()
    {
        m_gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        m_player = m_gameManager.Player;
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(m_player.transform.position);
    }

    public void ArriveAtDoor()
    {
        transform.position = m_doorLocation;
    }

    public void Reject()
    {
        m_gameManager.IncrementVisitorIndex();
        Destroy(gameObject);

    }

    public void Accept()
    {
        transform.position = m_cabinLocation;
        m_gameManager.IncrementVisitorIndex();
    }
}
