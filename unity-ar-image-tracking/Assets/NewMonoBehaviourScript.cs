using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARImageTracker : MonoBehaviour
{
    [SerializeField] private ARTrackedImageManager trackedImageManager;

    [System.Serializable]
    public class MarkerObject
    {
        public string imageName;
        public GameObject prefab;
        public AudioClip appearSound;
    }

    [SerializeField] private List<MarkerObject> markerObjects = new List<MarkerObject>();
    private readonly Dictionary<string, GameObject> spawnedObjects = new Dictionary<string, GameObject>();

    private void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += TrackedImagesChanged;
    }

    private void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= TrackedImagesChanged;
    }

    private void TrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        foreach (var trackedImage in eventArgs.added)
        {
            CreateObject(trackedImage);
        }

        foreach (var trackedImage in eventArgs.updated)
        {
            UpdateObject(trackedImage);
        }

        foreach (var trackedImage in eventArgs.removed)
        {
            DestroyObject(trackedImage);
        }
    }

    private void CreateObject(ARTrackedImage trackedImage)
    {
        string imageName = trackedImage.referenceImage.name;

        foreach (var markerObject in markerObjects)
        {
            if (markerObject.imageName == imageName)
            {
                GameObject newObject = Instantiate(markerObject.prefab, trackedImage.transform);
                spawnedObjects[imageName] = newObject;

                if (markerObject.appearSound != null)
                {
                    AudioSource audioSource = newObject.AddComponent<AudioSource>();
                    audioSource.clip = markerObject.appearSound;
                    audioSource.loop = true;
                    audioSource.Play();
                }

                break;
            }
        }
    }

    private void UpdateObject(ARTrackedImage trackedImage)
    {
        string imageName = trackedImage.referenceImage.name;

        if (spawnedObjects.TryGetValue(imageName, out GameObject obj))
        {
            if (trackedImage.trackingState == TrackingState.Tracking)
            {
                obj.SetActive(true);
                obj.transform.position = trackedImage.transform.position;
                obj.transform.rotation = trackedImage.transform.rotation;

                AudioSource audioSource = obj.GetComponent<AudioSource>();
                if (audioSource && !audioSource.isPlaying)
                {
                    audioSource.Play();
                }
            }
            else
            {
                obj.SetActive(false);
                AudioSource audioSource = obj.GetComponent<AudioSource>();
                if (audioSource)
                {
                    audioSource.Stop();
                }
            }
        }
    }

    private void DestroyObject(ARTrackedImage trackedImage)
    {
        string imageName = trackedImage.referenceImage.name;

        if (spawnedObjects.TryGetValue(imageName, out GameObject obj))
        {
            Destroy(obj);
            spawnedObjects.Remove(imageName);
        }
    }
}
