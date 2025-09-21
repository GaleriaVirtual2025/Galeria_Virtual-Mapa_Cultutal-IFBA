using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public float xSens, ySens;
    public float xCameraRotation, yCameraRotation;
    public Transform orientation;
    public Transform playerBody;
    private void Start()
    {
        // Cursor.lockState = CursorLockMode.Locked;
        // Cursor.visible = false;

        // Initialize camera rotation
        xCameraRotation = 0f;
        yCameraRotation = playerBody.eulerAngles.y; // Start with the player's body rotation
    }

    private void Update()
    {
        // Mouse Input for Camera Rotation
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * xSens;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * ySens;

        yCameraRotation += mouseX;
        xCameraRotation -= mouseY;

        xCameraRotation = Mathf.Clamp(xCameraRotation, -90f, 90f);

        // Apply camera rotation
        transform.rotation = Quaternion.Euler(xCameraRotation, yCameraRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yCameraRotation, 0);

        // Update player rotation to follow the camera rotation
        playerBody.rotation = Quaternion.Euler(0, yCameraRotation, 0);  // Rotates the player's body to match the camera's direction
    }
}
