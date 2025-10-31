using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro; // Or use UnityEngine.UI for legacy Text
using System.Collections.Generic;

public class ImageTrackingHandler : MonoBehaviour
{
    private ARTrackedImageManager trackedImageManager;
    public static ARAnchorManager anchorManager;

    public GameObject prefabToSpawn;

    //private GameObject spawnedObject;
    public GameObject spawnedObject;

    //private List<ARAnchor> aRAnchors = new List<ARAnchor>();

    public TextMeshProUGUI debugText; // For TMP — or use public Text for legacy
    public TextMeshProUGUI debugText2;

    void Awake()
    {
        trackedImageManager = GetComponent<ARTrackedImageManager>();
        anchorManager= GetComponent<ARAnchorManager>();
    }

    void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        foreach (var added in eventArgs.added)
        {
            //added is ARTrackedImage
            var imageName = added.referenceImage.name;
            debugText.text = $"🟢 Added: {imageName}";
           

            // Only add anchor if not already placed
            if (!Tracker.aRAnchors.ContainsKey(imageName))
            {
                Pose pose = new Pose(added.transform.position, added.transform.rotation);

                // Create a Room Anchor at the image location
                ARAnchor anchor = added.GetComponent<ARAnchor>();

                if(anchor == null) {
                    anchor = added.gameObject.AddComponent<ARAnchor>();
                }

                if (anchor != null)
                {
                    //spawne object on the position of the anchor
                    //prefabToSpawn is the gameObject you want to spawn
                    GameObject spawned = Instantiate(prefabToSpawn, added.transform.position, Quaternion.identity);

                    


                    //spawnedPrefabs.Add(imageName, spawned);
                    spawned.transform.SetParent(added.transform);

                    /*we set spawned object to be a child of the anchor image "added" and we set its position to Vector3(0,0,0) relative to its parent
                     so the spawned object should snap after spawning right on top of the anchored image*/

                    Debug.Log(added.transform.position);

                    spawned.transform.localPosition = new Vector3(0,0,0);// localPosition is relative to the parent "added" 
                    spawned.transform.localRotation = Quaternion.identity;//Quaternion.identity to set the rotation of the spawned object to the rotation of the prefabToSpawn
                    Tracker.aRAnchors.Add(imageName, anchor);


                    Debug.Log("Spawned with Room Anchor: " + imageName);

                    //we use 3 point anchors to use the triangulation method to best place virtual objects in the seane !!!! still under developped "only works if the three points are image anchors not object anchors
                   /* if (Tracker.aRAnchors.Count == 3)
                    {
                        Vector3 origin = Tracker.aRAnchors["A"].transform.position;
                        Vector3 xDir = (Tracker.aRAnchors["B"].transform.position - origin).normalized;
                        Vector3 tempY = (Tracker.aRAnchors["C"].transform.position - origin).normalized;
                        Vector3 zDir = Vector3.Cross(xDir, tempY).normalized;
                        Vector3 yDir = Vector3.Cross(zDir, xDir); // Ensure orthogonality

                        Matrix4x4 localToWorld = new Matrix4x4();
                        localToWorld.SetColumn(0, new Vector4(xDir.x, xDir.y, xDir.z, 0));
                        localToWorld.SetColumn(1, new Vector4(yDir.x, yDir.y, yDir.z, 0));
                        localToWorld.SetColumn(2, new Vector4(zDir.x, zDir.y, zDir.z, 0));
                        localToWorld.SetColumn(3, new Vector4(origin.x, origin.y, origin.z, 1));
                    }*/
                }
                else
                {
                    Debug.LogWarning("Failed to create room anchor.");
                }
            }
        }


        //just for debuging to the console
        foreach (var updated in eventArgs.updated)
        {
            var state = updated.trackingState;
            debugText.text = $"🟡 Updated: {updated.referenceImage.name} — {state}";

            if (spawnedObject != null)
            {
                //debugText2.text = $"updated";
                //spawnedObject.transform.position = updated.transform.position;
                //spawnedObject.transform.rotation = updated.transform.rotation;
            } 
        }

        foreach (var removed in eventArgs.removed)
        {
            debugText.text = $"🔴 Removed: {removed.referenceImage.name}";
        }
    }
}