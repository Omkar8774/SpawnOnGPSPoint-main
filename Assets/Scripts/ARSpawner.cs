using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARSpawner : MonoBehaviour
{
    public GameObject arPrefab;
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;
    private bool hasSpawned = false;
    private List<LocationEntry> nearbyTargets = new();
    private HashSet<string> spawnedKeys = new(); 

    public void SetTargets(List<LocationEntry> entries)
    {
        nearbyTargets = entries;
        spawnedKeys.Clear();
        EnablePlaneDetection(false);
    }

    void Update()
    {
        if (nearbyTargets == null || nearbyTargets.Count == 0) return;

        var current = Input.location.lastData;

        foreach (var entry in nearbyTargets)
        {
            string key = $"{entry.name}_{entry.latitude}_{entry.longitude}";
            if (spawnedKeys.Contains(key)) continue;

            if (LocationManager.Instance.IsWithinRadius(entry.latitude, entry.longitude, 50))
            {
                Vector3 offset = GeoUtils.GPSOffset(current.latitude, current.longitude, entry.latitude, entry.longitude);
                Vector3 spawnPos = Camera.main.transform.position + offset;

                Instantiate(arPrefab, spawnPos, Quaternion.identity);
                HideAllPlanes();
                spawnedKeys.Add(key);
                Debug.Log($"Spawned prefab at GPS location: {entry.name}");
            }
        }
    }

    void EnablePlaneDetection(bool enable)
    {
        planeManager.enabled = enable;

        foreach (var plane in planeManager.trackables)
        {
            plane.gameObject.SetActive(enable);
        }
    }

    void HideAllPlanes()
    {
        foreach (var plane in planeManager.trackables)
        {
            plane.gameObject.SetActive(false);
        }
    }

}