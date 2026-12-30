using UnityEngine;

public class LookAt : MonoBehaviour
{
    [SerializeField] private Transform m_player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(m_player.position);
    }
}
