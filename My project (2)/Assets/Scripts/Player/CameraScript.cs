using UnityEngine;
using UnityEngine.InputSystem;

public class CameraScript : MonoBehaviour
{
    [SerializeField] private InputActionReference lookAction;

    [SerializeField] float mouseSensitivty = 10f;
    [SerializeField] float pitch = 0f;
    [SerializeField] float yaw = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 mouseDelta = lookAction.action.ReadValue<Vector2>();

        pitch -= mouseDelta.y * mouseSensitivty;
        yaw += mouseDelta.x * mouseSensitivty;
        pitch = Mathf.Clamp(pitch, -85f, 85f);
        //Camera yaw
        transform.parent.localRotation = Quaternion.Euler(0, yaw, 0);
        //Camera pitch
        transform.localRotation = Quaternion.Euler(pitch, 0, 0);
    }
    private void OnEnable()
    {
        lookAction.action.Enable();
    }
}


