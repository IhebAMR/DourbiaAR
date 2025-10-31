using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class Tracker : MonoBehaviour
{

    public static ARAnchorManager anchorManager;

    public GameObject spawnedObject;

    public static Dictionary<string, ARAnchor> aRAnchors = new();

    void Awake()
    {
        anchorManager = GetComponent<ARAnchorManager>();
    }
    public void AddAnchorFromPose(string name, Pose pose)
    {
        if (aRAnchors.ContainsKey(name)) return;


        GameObject anchorGO = new GameObject(name);
        anchorGO.transform.position = pose.position;
        anchorGO.transform.rotation = pose.rotation;
        ARAnchor anchor = anchorGO.AddComponent<ARAnchor>();

        //ARAnchor anchor = anchorManager.AddAnchor(pose); // use anchor manager



        if (anchor != null)
        {
            aRAnchors.Add(name, anchor);
            
            // Spawn prefab
            if (spawnedObject != null)
            {
                GameObject obj = Instantiate(spawnedObject, anchor.transform);
                obj.transform.localPosition = Vector3.zero;
                obj.transform.localRotation = Quaternion.identity;
            }

            Debug.Log("Anchor added from object detection: " + name);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
