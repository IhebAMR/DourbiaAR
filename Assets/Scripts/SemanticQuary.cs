// Guard Niantic Lightship semantics reference to avoid compile errors when the package isn't installed
#if LIGHTSHIP_SEMANTICS_AVAILABLE
using Niantic.Lightship.AR.Semantics;
#endif
using TMPro;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.InputSystem; // New Input System

// Compile the full implementation only if Lightship Semantics is available
#if LIGHTSHIP_SEMANTICS_AVAILABLE
public class SemanticQuary : MonoBehaviour
{
    [System.Serializable]
    public struct StringColorPair
    {
        public string Channel;
        public Color Color;
    }

    public ARCameraManager _cameraMan;
    public ARSemanticSegmentationManager _semanticMan;

    [SerializeField] private Canvas canvas;
    public TMP_Text _text;
    public Material _material;
    public RawImage _image;

    private List<RawImage> activeImages = new List<RawImage>();

    [SerializeField] private List<StringColorPair> channelColors;
    private Dictionary<string, Color > channel_color;

    public GameObject obj;

    //private string _channel = "ground";
    private float timer = 0.0f;

    private void OnEnable()
    {
        //_image.enabled = false;
        _cameraMan.frameReceived += CameraManOnframeReceived;
    }

    private void OnDisable()
    {
        _cameraMan.frameReceived -= CameraManOnframeReceived;
    }

    private void CameraManOnframeReceived(ARCameraFrameEventArgs args)
    {
       
        if (!_semanticMan.subsystem.running)
            return;

        foreach (var image in activeImages)
        {
            if (image != null)
                Destroy(image.gameObject);
        }
        activeImages.Clear();

        foreach (var _channel in _semanticMan.ChannelNames)
        {
           // Debug.Log(_channel);
            Matrix4x4 mat = Matrix4x4.identity;
            var texture = _semanticMan.GetSemanticChannelTexture(_channel, out mat);

            if (texture != null && channel_color.ContainsKey(_channel))// display texture only on given channels in the list channel_color (set manualy)
            {
                Matrix4x4 cameraMatrix = args.displayMatrix ?? Matrix4x4.identity; //the matrix used to set the mask on the spawnedImage material so it shows only on the needed channel

                RawImage spawnedImage = Instantiate(_image, canvas.transform);
                spawnedImage.name = _channel;

                Material matInstance = new Material(_material); // clone the base material

                matInstance.SetColor("_Color", channel_color[_channel]);
                matInstance.SetTexture("_SemanticTex", texture);
                matInstance.SetMatrix("_SemanticMat", mat);
                spawnedImage.material = matInstance;


                activeImages.Add(spawnedImage);
            }
        }
    }

    //runs on the first frame before the start function
    void Awake()
    {

        //pair each channel name with its texture color
        channel_color = new Dictionary<string, Color>();
        foreach (var pair in channelColors)
        {
            channel_color[pair.Channel] = pair.Color;
        }
    }

    private void Update()
    {

        if (!_semanticMan.subsystem.running)
        {
            Debug.Log("Semantic subsystem not running.");
            _text.text = "Waiting for AR data...";
            return;
        }


        //old mechanism to determine the channel only when its clicked on the screen

        /*

        // Check for mouse input
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 pos = Mouse.current.position.ReadValue();
            HandleTouchOrClick(pos);
        }

        // Check for touchscreen input
        else if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Vector2 pos = Touchscreen.current.primaryTouch.position.ReadValue();
            HandleTouchOrClick(pos);
        }*/
    }
    /*
    private void HandleTouchOrClick(Vector2 pos)
    {




        Vector2 screenPos;

        if (pos.x > 0 && pos.x < Screen.width && pos.y > 0 && pos.y < Screen.height)
        {
            timer += Time.deltaTime;
            _image.enabled = true;
            Debug.Log("clicked");

            if (timer > 0.05f)
            {
              var list = _semanticMan.GetChannelNamesAt((int)pos.x, (int)pos.y);
              //var channels = _semanticMan.GetAllChannelNames();
              //  Debug.Log("Available channels: " + string.Join(", ", channels));
              

                 //  if (list.Contains("ground"))
                //   {
                //       Ray ray = Camera.main.ScreenPointToRay(pos);
                //       Vector3 placePosition = ray.GetPoint(10f); // 10 units forward
                 //      GameObject placedObj = Instantiate(obj, placePosition, Quaternion.identity);
                //   }
                

                screenPos = pos;


                Ray ray = Camera.main.ScreenPointToRay(screenPos);
                RaycastHit hit;


                Debug.Log(screenPos);



                if (Physics.Raycast(ray, out hit))
                {
                    Debug.Log("Hit object: " + hit.collider.gameObject.name);

                    // You can do something with the hit object:
                    // hit.collider.gameObject.GetComponent<Renderer>().material.color = Color.red;

                    // Or get position and normal:
                    Vector3 hitPoint = hit.point;
                    Vector3 normal = hit.normal;
                }
                else
                {
                    Debug.Log("No object hit.");
                }



                if (list.Count > 0)
                {
                    Debug.Log(list[0]);
                    _channel = list[0];
                    _text.text = _channel;
                }
                else
                {
                    _text.text = "?";
                }

                timer = 0.0f;
            }
        }
    }*/
}
#else
public class SemanticQuary : MonoBehaviour
{
    void Awake()
    {
        Debug.LogError("Niantic Lightship Semantics package missing or incompatible. Install/enable it and define LIGHTSHIP_SEMANTICS_AVAILABLE, or disable/remove SemanticQuary.");
        enabled = false;
    }
}
#endif
