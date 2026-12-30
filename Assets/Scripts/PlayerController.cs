using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float baseMoveSpeed;
    public enum InteractState { Interacting, Not_Interacting };
    public bool lockMovement;
    [SerializeField] GameObject other; 
    [SerializeField] private InteractState interactState; 
    [SerializeField] private GameObject head;

    //[SerializeField] FirstPersonPlayerInput playerInput;
    void Start()
    {
        baseMoveSpeed = 10.0f;
        Cursor.lockState = CursorLockMode.Locked;
        lockMovement = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (lockMovement) return;
        //movement
        transform.position += transform.forward * Input.GetAxis("Vertical") * baseMoveSpeed * Time.deltaTime;
        transform.position += transform.right * Input.GetAxis("Horizontal") * baseMoveSpeed * Time.deltaTime;
        if (Input.GetKeyUp(KeyCode.E) && interactState == InteractState.Interacting)
        {
            Debug.Log("Interact!!!");
            other.gameObject.SendMessage("Interact");
        }
    }

    private void FixedUpdate()
    {
        RaycastHit hit;
        if (Physics.Raycast(head.transform.position, head.transform.TransformDirection(Vector3.forward),
            out hit, 5.0f))
        {
            Debug.DrawRay(head.transform.position, head.transform.TransformDirection(Vector3.forward) * hit.distance, Color.red);
            if (hit.collider.CompareTag("Interactable"))
            {
                interactState = InteractState.Interacting;
                other = hit.collider.gameObject;
            }
        }
        else
        {
            interactState = InteractState.Not_Interacting;
            other = null;
            Debug.DrawRay(head.transform.position, head.transform.TransformDirection(Vector3.forward) * 5, Color.blue);
        }
    }
}
