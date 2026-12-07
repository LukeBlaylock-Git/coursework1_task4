using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;

    private Rigidbody rb;
    private Vector2 moveInput;
    [SerializeField] private float movementSpeed = 3.0f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = moveAction.action.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        Vector3 direction = (transform.right * moveInput.x) + (transform.forward * moveInput.y);
        Vector3 movement = direction * movementSpeed * Time.fixedDeltaTime;
        Vector3 currentPos = rb.position;
        rb.MovePosition(currentPos + movement);
    }
    private void OnEnable()
    {
        moveAction.action.Enable();
    }
}

