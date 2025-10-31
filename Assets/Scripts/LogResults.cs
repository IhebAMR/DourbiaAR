using System;
using System.Collections;
using System.Collections.Generic;
#if LIGHTSHIP_OD_AVAILABLE
using Niantic.Lightship.AR.ObjectDetection;
#endif
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.InputSystem.UI;

#if LIGHTSHIP_OD_AVAILABLE
public class LogResults : MonoBehaviour
{
    [Header("ARDK Object Detection")]
    [SerializeField] private ARObjectDetectionManager _objectDetectionManager;
    [SerializeField] private float confidenceThreshold = 0.5f;

    [Header("UI References")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private GameObject detectionLabelPrefab;
    [SerializeField] private Image detectionOutlinePrefab;

    [Header("Avatar Settings")]
    [SerializeField] private GameObject avatarPrefab;
    [SerializeField, Range(0.01f, 1f)] private float avatarScale = 0.05f; // adjustable in Inspector
    [SerializeField] private bool dynamicScale = false; // toggle dynamic scaling by detection box size

    private List<(Rect rect, string label, GameObject uiNametag)> _activeLabels = new List<(Rect, string, GameObject)>();
    private List<Image> _activeOutlines = new List<Image>();
    private Dictionary<string, GameObject> _spawnedAvatars = new Dictionary<string, GameObject>();
    private Camera _arCamera;

    [Obsolete]
    void Awake()
    {
        // Create Canvas if not assigned
        if (canvas == null)
        {
            CreateCanvas();
        }

        // Create EventSystem if it doesn't exist
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        // Create UI prefabs if not assigned
        if (detectionLabelPrefab == null)
        {
            CreateDetectionLabelPrefab();
        }

        if (detectionOutlinePrefab == null)
        {
            CreateDetectionOutlinePrefab();
        }
    }

    void Start()
    {
        _arCamera = Camera.main;

        if (_arCamera == null)
        {
            Debug.LogError("Main camera not found!");
            return;
        }

        if (_objectDetectionManager == null)
        {
            Debug.LogError("ARObjectDetectionManager not assigned!");
            return;
        }

        if (avatarPrefab == null)
        {
            Debug.LogWarning("Avatar prefab not assigned! Assign it in the Inspector.");
        }

        Debug.Log($"Avatar prefab assigned: {avatarPrefab != null}");
        Debug.Log($"Canvas assigned: {canvas != null}");
        Debug.Log($"Object Detection Manager assigned: {_objectDetectionManager != null}");

        _objectDetectionManager.enabled = true;
        _objectDetectionManager.MetadataInitialized += ObjectDetectionManagerOnMetadataInitialized;
    }

    private void CreateCanvas()
    {
        GameObject canvasObj = new GameObject("DetectionCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        // Add CanvasScaler
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // Add GraphicRaycaster
        canvasObj.AddComponent<GraphicRaycaster>();

        // Create EventSystem if it doesn't exist
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
    }

    private void CreateDetectionLabelPrefab()
    {
        GameObject labelObj = new GameObject("DetectionLabel");
        labelObj.transform.SetParent(canvas.transform, false);

        // Add Text component
        Text labelText = labelObj.AddComponent<Text>();
        labelText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        labelText.fontSize = 24;
        labelText.alignment = TextAnchor.MiddleCenter;
        labelText.color = Color.white;

        // Add background image
        GameObject background = new GameObject("Background");
        background.transform.SetParent(labelObj.transform, false);
        Image bgImage = background.AddComponent<Image>();
        bgImage.color = new Color(0, 0, 0, 0.5f);

        // Configure RectTransform
        RectTransform rectTransform = labelObj.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(200, 50);

        detectionLabelPrefab = labelObj;
        detectionLabelPrefab.SetActive(false);
    }

    private void CreateDetectionOutlinePrefab()
    {
        GameObject outlineObj = new GameObject("DetectionOutline");
        outlineObj.transform.SetParent(canvas.transform, false);

        Image outlineImage = outlineObj.AddComponent<Image>();
        outlineImage.color = Color.green;
        outlineImage.type = Image.Type.Sliced;

        detectionOutlinePrefab = outlineImage;
        outlineObj.SetActive(false);
    }

    private void ObjectDetectionManagerOnMetadataInitialized(ARObjectDetectionModelEventArgs obj)
    {
        _objectDetectionManager.ObjectDetectionsUpdated += ObjectDetectionManagerOnObjectDetectionsUpdated;
    }

    private void OnDestroy()
    {
        if (_objectDetectionManager != null)
        {
            _objectDetectionManager.MetadataInitialized -= ObjectDetectionManagerOnMetadataInitialized;
            _objectDetectionManager.ObjectDetectionsUpdated -= ObjectDetectionManagerOnObjectDetectionsUpdated;
        }
    }

    private void ObjectDetectionManagerOnObjectDetectionsUpdated(ARObjectDetectionsUpdatedEventArgs obj)
    {
        // Cleanup previous frame's UI elements
        foreach (var item in _activeLabels)
        {
            if (item.uiNametag != null)
                Destroy(item.uiNametag.gameObject);
        }
        _activeLabels.Clear();

        foreach (var outline in _activeOutlines)
        {
            if (outline != null)
                Destroy(outline.gameObject);
        }
        _activeOutlines.Clear();

        var result = obj.Results;
        if (result == null) return;

        int width = Screen.width;
        int height = Screen.height;
        ScreenOrientation orientation = Screen.orientation;

        Debug.Log($"Screen dimensions: {width}x{height}");
        Debug.Log("Detected object count: " + result.Count);

        for (int i = 0; i < result.Count; i++)
        {
            var detection = result[i];
            var categories = detection.GetConfidentCategorizations(confidenceThreshold);

            if (categories.Count <= 0) continue;

            categories.Sort((a, b) => b.Confidence.CompareTo(a.Confidence));
            string label = categories[0].CategoryName;
            float confidence = categories[0].Confidence;

            Rect rect = detection.CalculateRect(width, height, orientation);
            rect.y -= rect.height;

            Debug.Log($"Detection rect: {rect}");

            // Spawn outline UI
            Image outline = Instantiate(detectionOutlinePrefab, canvas.transform);
            RectTransform rtOutline = outline.rectTransform;
            rtOutline.position = new Vector3(rect.x + rect.width / 2, rect.y + rect.height / 2, 0);
            rtOutline.sizeDelta = new Vector2(rect.width, rect.height);

            // Spawn label UI
            GameObject nametag = Instantiate(detectionLabelPrefab, outline.transform);
            nametag.SetActive(true);
            Text uiText = nametag.GetComponentInChildren<Text>();
            uiText.text = $"{label} ({confidence:F2})";

            _activeLabels.Add((rect, label, nametag));
            _activeOutlines.Add(outline);

            // Avatar spawning
            Vector3 screenPos = new Vector3(rect.x + rect.width / 2, rect.y + rect.height / 2, 0);
            Ray ray = _arCamera.ScreenPointToRay(screenPos);
            Vector3 worldPos;

            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                worldPos = hit.point;
            }
            else
            {
                worldPos = ray.GetPoint(2f); // Default 2 meters ahead
            }

            Debug.Log($"Calculated world position: {worldPos}");

            if (!_spawnedAvatars.ContainsKey(label))
            {
                if (avatarPrefab != null)
                {
                    GameObject avatar = Instantiate(avatarPrefab, worldPos, Quaternion.identity);

                    // Apply base scale
                    float scale = avatarScale;

                    // Optionally scale relative to detection size
                    if (dynamicScale)
                    {
                        float scaleFactor = Mathf.Clamp(rect.width / Screen.width, 0.02f, 0.2f);
                        scale *= scaleFactor;
                    }

                    avatar.transform.localScale = Vector3.one * scale;

                    _spawnedAvatars[label] = avatar;
                    Debug.Log($"Spawned avatar for '{label}' at {worldPos} with scale {scale}");
                }
            }
            else
            {
                _spawnedAvatars[label].transform.position = worldPos;
            }
        }
    }
}
#else
public class LogResults : MonoBehaviour
{
    [Obsolete]
    void Awake()
    {
        Debug.LogError("Niantic Lightship Object Detection package is missing or not compatible. Install/enable it and define LIGHTSHIP_OD_AVAILABLE, or disable/remove LogResults.");
        enabled = false;
    }
}
#endif
