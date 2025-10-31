// 10/31/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;

public class AdjustCameraToAvatar : MonoBehaviour
{
    public Camera mainCamera; // Assign your Main Camera here
    public GameObject avatar; // Assign your Avatar GameObject here

    void Start()
    {
        if (mainCamera != null && avatar != null)
        {
            AdjustCameraToFitAvatar();
        }
        else
        {
            Debug.LogWarning("Main Camera or Avatar is not assigned.");
        }
    }

    void AdjustCameraToFitAvatar()
    {
        // Get the bounds of the avatar
        Renderer avatarRenderer = avatar.GetComponent<Renderer>();
        if (avatarRenderer != null)
        {
            Bounds avatarBounds = avatarRenderer.bounds;
            Vector3 avatarCenter = avatarBounds.center;
            float avatarHeight = avatarBounds.size.y;

            // Adjust camera position to frame the avatar
            mainCamera.transform.position = avatarCenter + new Vector3(0, avatarHeight * 2, -avatarHeight * 2);
            mainCamera.transform.LookAt(avatarCenter);

            // Adjust field of view based on avatar size
            mainCamera.fieldOfView = Mathf.Clamp(60, 30, 90);
        }
        else
        {
            Debug.LogWarning("Avatar does not have a Renderer component.");
        }
    }
}
