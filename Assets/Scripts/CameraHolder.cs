using System.Collections;
using System.Collections.Generic;
//using Unity.VisualScripting;
using UnityEngine;

public class CameraHolder : MonoBehaviour
{
    public Transform cameraPosition;
    public float smoothSpeed = 2f; // Smoothing speed
    public float maxCamPosition = 1.85f;
    public float minCamPosition = 1.05f;

    private void Start()
    {
        transform.position = cameraPosition.position;
    }

    void LateUpdate()
    {
        // Smooth the camera movement for vertical position
        Vector3 targetPosition = cameraPosition.position;
        float smoothedY = Mathf.Lerp(transform.position.y, targetPosition.y, smoothSpeed * Time.deltaTime);
        float clampedY = Mathf.Clamp(smoothedY, cameraPosition.position.y - 0.90f, cameraPosition.position.y + 0.90f);

        // Keep the X and Z axes the same, just update Y for smooth vertical movement
        transform.position = new Vector3(cameraPosition.position.x, clampedY, cameraPosition.position.z);
    }
}
