using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private Transform player;
    private float mouseSensitivity;
    private float cameraVerticalRotation;
    public bool lockCamera;

    // Start is called before the first frame update
    void Start()
    {
        mouseSensitivity = 3f;
        lockCamera = false;
    }
    // Super meaningful comment
    // Update is called once per frame
    void Update()
    {
        if (lockCamera) return;
        float inputX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float inputY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        cameraVerticalRotation -= inputY;
        cameraVerticalRotation = Mathf.Clamp(cameraVerticalRotation, -90f, 90f);
        transform.localEulerAngles = Vector3.right * cameraVerticalRotation;

        player.Rotate(Vector3.up * inputX);
    }
}

//beep boop