using Unity.VisualScripting;
using UnityEngine;

public class Thermometer : MonoBehaviour
{
    [SerializeField] private Transform m_minimumTransform;
    [SerializeField] private Transform m_maximumTransform;

    [SerializeField] private float m_temperature;
    //private float m_minimum;
    private float m_maximum;
    private float m_thermometerTarget;

    // Create a minimum, and maximum for our thermometer mercury liquid
    void Start()
    {
        //m_minimum = -2.0f; 
        m_maximum = 2.0f;
        transform.localPosition = m_minimumTransform.localPosition; // Set the liquid to the minimum location
    }

    // Every frame, set local position and local scale to align with current temperature. 0 is our absolute minimum, 40 is max, but it will clamp out.
    // Since it is local, no worries about scaling the whole model or parents.
    void Update()
    {
        m_thermometerTarget = Mathf.Clamp(m_temperature / 20, 0, m_maximum);

        transform.localPosition = new Vector3(transform.localPosition.x, m_thermometerTarget - 2, transform.localPosition.z); // Offset target by minimum location
        transform.localScale = new Vector3(transform.localScale.x, m_thermometerTarget, transform.localScale.z); // Set scale to target 
    }

    public void AddTemperature(int _temp)
    {
        m_temperature += _temp;
    }
}
