using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject Player { get; set; }
    [SerializeField] private List<Visitor> m_visitors;
    private int m_visitorIndex;
    void Start()
    {
        m_visitorIndex = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void IncrementVisitorIndex()
    {
        m_visitorIndex++;
    }

}
